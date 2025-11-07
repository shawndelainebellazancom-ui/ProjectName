// ============================================================================
// PLANNER SERVICE IMPLEMENTATION - gRPC Service
// ============================================================================

using Grpc.Core;
using ProjectName.Application.Agents;
using ProjectName.Contracts.Planner;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;

namespace ProjectName.PlannerService.Services;

public class PlannerServiceImpl : Contracts.Planner.PlannerService.PlannerServiceBase
{
    private readonly PlannerAgent _plannerAgent;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PlannerServiceImpl> _logger;

    public PlannerServiceImpl(
        PlannerAgent plannerAgent,
        IUnitOfWork unitOfWork,
        ILogger<PlannerServiceImpl> logger)
    {
        _plannerAgent = plannerAgent;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public override async Task<PlanResponse> ExecutePlan(
        PlanRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("PlannerService: Received plan request for Intent {IntentId}", 
            request.IntentId);

        try
        {
            // Retrieve or create intent
            var intent = await GetOrCreateIntentAsync(request, context.CancellationToken);

            // Execute planning
            var result = await _plannerAgent.ExecuteAsync(intent, context.CancellationToken);

            var response = new PlanResponse
            {
                Success = result.Success,
                PlanJson = result.Output ?? "{}",
                ThoughtId = result.Metadata?.GetValueOrDefault("ThoughtId")?.ToString() ?? "",
                ErrorMessage = result.Error ?? ""
            };

            // Add metadata
            if (result.Metadata != null)
            {
                foreach (var kvp in result.Metadata)
                {
                    response.Metadata.Add(kvp.Key, kvp.Value?.ToString() ?? "");
                }
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PlannerService: Error executing plan for Intent {IntentId}", 
                request.IntentId);

            return new PlanResponse
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public override async Task<PlanStatusResponse> GetPlanStatus(
        PlanStatusRequest request,
        ServerCallContext context)
    {
        try
        {
            var intentId = Guid.Parse(request.IntentId);

            var cycle = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intentId && c.Stage == "Plan")
                .OrderByDescending(c => c.Timestamp)
                .FirstOrDefaultAsync(context.CancellationToken);

            if (cycle == null)
            {
                return new PlanStatusResponse
                {
                    Status = "NotFound",
                    ProgressPercentage = 0
                };
            }

            var planJson = cycle.Output?.GetValueOrDefault("plan")?.ToString() ?? "{}";

            return new PlanStatusResponse
            {
                Status = cycle.Status,
                PlanJson = planJson,
                ProgressPercentage = cycle.Status == "Completed" ? 100 : 50
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PlannerService: Error getting plan status");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }

    public override async Task<CancelPlanResponse> CancelPlan(
        CancelPlanRequest request,
        ServerCallContext context)
    {
        try
        {
            var intentId = Guid.Parse(request.IntentId);

            var cycle = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intentId && c.Stage == "Plan" && c.Status == "InProgress")
                .FirstOrDefaultAsync(context.CancellationToken);

            if (cycle == null)
            {
                return new CancelPlanResponse
                {
                    Success = false,
                    Message = "No in-progress plan found"
                };
            }

            cycle.Lock("Cancelled by user");
            await _unitOfWork.SaveChangesAsync(context.CancellationToken);

            return new CancelPlanResponse
            {
                Success = true,
                Message = "Plan cancelled successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PlannerService: Error cancelling plan");
            return new CancelPlanResponse
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    // ====================================================================
    // HELPER METHODS
    // ====================================================================

    private async Task<Intent> GetOrCreateIntentAsync(
        PlanRequest request,
        CancellationToken cancellationToken)
    {
        if (Guid.TryParse(request.IntentId, out var intentId))
        {
            var existing = await _unitOfWork.Repository<Intent>()
                .GetByIdAsync(intentId, cancellationToken);

            if (existing != null)
                return existing;
        }

        // Create new intent
        var intent = new Intent
        {
            Goal = request.Goal,
            Scope = request.Scope,
            Level = request.Level,
            DisplayName = $"Plan: {request.Goal}"
        };

        await _unitOfWork.Repository<Intent>().AddAsync(intent, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return intent;
    }
}
