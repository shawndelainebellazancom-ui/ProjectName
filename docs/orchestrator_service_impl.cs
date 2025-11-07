// ============================================================================
// ORCHESTRATOR SERVICE IMPLEMENTATION - gRPC Service
// ============================================================================

using Grpc.Core;
using ProjectName.Application.Agents;
using ProjectName.Contracts.Orchestrator;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using System.Text.Json;

namespace ProjectName.OrchestratorService.Services;

public class OrchestratorServiceImpl : Contracts.Orchestrator.OrchestratorService.OrchestratorServiceBase
{
    private readonly OrchestratorAgent _orchestratorAgent;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OrchestratorServiceImpl> _logger;

    public OrchestratorServiceImpl(
        OrchestratorAgent orchestratorAgent,
        IUnitOfWork unitOfWork,
        ILogger<OrchestratorServiceImpl> logger)
    {
        _orchestratorAgent = orchestratorAgent;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<CycleResponse> ExecuteCycle(
        CycleRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("OrchestratorService: Received cycle request for Intent {IntentId}", 
            request.IntentId);

        try
        {
            // Retrieve intent
            var intentId = Guid.Parse(request.IntentId);
            var intent = await _unitOfWork.Repository<Intent>()
                .GetByIdAsync(intentId, context.CancellationToken);

            if (intent == null)
            {
                return new CycleResponse
                {
                    Success = false,
                    ErrorMessage = $"Intent {intentId} not found"
                };
            }

            // Execute PMCR-O cycle
            var result = await _orchestratorAgent.ExecuteAsync(intent, context.CancellationToken);

            // Parse cycle results
            var cycleResults = result.Metadata?
                .GetValueOrDefault("CycleResults") as List<ProjectName.Domain.ValueObjects.AgentResult> 
                ?? new List<ProjectName.Domain.ValueObjects.AgentResult>();

            var response = new CycleResponse
            {
                Success = result.Success,
                Message = result.Output ?? "",
                TotalStages = cycleResults.Count,
                SuccessfulStages = cycleResults.Count(r => r.Success),
                ErrorMessage = result.Error ?? ""
            };

            // Add stage results
            foreach (var stageResult in cycleResults)
            {
                var stageResponse = new StageResult
                {
                    Stage = stageResult.Stage,
                    Success = stageResult.Success,
                    OutputJson = stageResult.Output ?? "{}",
                    Error = stageResult.Error ?? ""
                };

                if (stageResult.Metadata != null)
                {
                    foreach (var kvp in stageResult.Metadata)
                    {
                        stageResponse.Metadata.Add(kvp.Key, kvp.Value?.ToString() ?? "");
                    }
                }

                response.StageResults.Add(stageResponse);
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OrchestratorService: Error executing cycle for Intent {IntentId}", 
                request.IntentId);

            return new CycleResponse
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public override async Task<CycleStatusResponse> GetCycleStatus(
        CycleStatusRequest request,
        ServerCallContext context)
    {
        try
        {
            var intentId = Guid.Parse(request.IntentId);

            var cycles = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intentId)
                .OrderBy(c => c.Timestamp)
                .ToListAsync(context.CancellationToken);

            if (!cycles.Any())
            {
                return new CycleStatusResponse
                {
                    Status = "NotStarted",
                    ProgressPercentage = 0
                };
            }

            var lastCycle = cycles.Last();
            var completedStages = cycles.Where(c => c.Status == "Completed")
                .Select(c => c.Stage)
                .ToList();

            var totalStages = 5; // Plan, Make, Check, Reflect/Optimize
            var progressPercentage = (completedStages.Count * 100) / totalStages;

            var response = new CycleStatusResponse
            {
                Status = lastCycle.Status,
                CurrentStage = lastCycle.Stage,
                ProgressPercentage = progressPercentage
            };

            response.CompletedStages.AddRange(completedStages);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OrchestratorService: Error getting cycle status");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task StreamCycleProgress(
        CycleProgressRequest request,
        IServerStreamWriter<CycleProgressUpdate> responseStream,
        ServerCallContext context)
    {
        try
        {
            var intentId = Guid.Parse(request.IntentId);

            // This is a simplified implementation
            // In production, you'd use a real-time event streaming mechanism

            var stages = new[] { "Plan", "Make", "Check", "Reflect", "Optimize" };
            var currentProgress = 0;

            foreach (var stage in stages)
            {
                // Check for cancellation
                if (context.CancellationToken.IsCancellationRequested)
                    break;

                // Query current cycle status
                var cycle = await _unitOfWork.Repository<Cycle>()
                    .Query(c => c.IntentId == intentId && c.Stage == stage)
                    .FirstOrDefaultAsync(context.CancellationToken);

                if (cycle != null)
                {
                    currentProgress += 20;

                    var update = new CycleProgressUpdate
                    {
                        CurrentStage = stage,
                        Status = cycle.Status,
                        ProgressPercentage = currentProgress,
                        Message = $"Stage {stage} is {cycle.Status}"
                    };

                    await responseStream.WriteAsync(update, context.CancellationToken);

                    if (cycle.IsTerminal())
                    {
                        if (cycle.Status == "Failed")
                            break; // Stop if a stage failed
                    }
                }

                // Wait a bit before checking next stage
                await Task.Delay(1000, context.CancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OrchestratorService: Error streaming cycle progress");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<CancelCycleResponse> CancelCycle(
        CancelCycleRequest request,
        ServerCallContext context)
    {
        try
        {
            var intentId = Guid.Parse(request.IntentId);

            var inProgressCycles = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intentId && c.Status == "InProgress")
                .ToListAsync(context.CancellationToken);

            if (!inProgressCycles.Any())
            {
                return new CancelCycleResponse
                {
                    Success = false,
                    Message = "No in-progress cycles found"
                };
            }

            foreach (var cycle in inProgressCycles)
            {
                cycle.Lock("Cancelled by user");
            }

            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            return new CancelCycleResponse
            {
                Success = true,
                Message = $"Cancelled {inProgressCycles.Count} in-progress cycle(s)"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OrchestratorService: Error cancelling cycle");
            return new CancelCycleResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }
}
