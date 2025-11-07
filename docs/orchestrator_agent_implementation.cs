// ============================================================================
// ORCHESTRATOR AGENT - Manages PMCR-O Lifecycle
// Coordinates the flow: Plan → Make → Check → Reflect → Optimize
// ============================================================================

using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.ValueObjects;
using System.Text.Json;

namespace ProjectName.Application.Agents;

public class OrchestratorAgent : AgentBase
{
    private readonly PlannerAgent _planner;
    private readonly MakerAgent _maker;
    private readonly CheckerAgent _checker;
    private readonly ReflectorAgent _reflector;
    private readonly OptimizerAgent _optimizer;

    public OrchestratorAgent(
        IUnitOfWork unitOfWork,
        ILogger<OrchestratorAgent> logger,
        PlannerAgent planner,
        MakerAgent maker,
        CheckerAgent checker,
        ReflectorAgent reflector,
        OptimizerAgent optimizer) 
        : base(unitOfWork, logger)
    {
        _planner = planner;
        _maker = maker;
        _checker = checker;
        _reflector = reflector;
        _optimizer = optimizer;
    }

    public override async Task<AgentResult> ExecuteAsync(
        Intent intent, 
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("ORCHESTRATOR: Starting PMCR-O cycle for Intent {IntentId}", intent.Id);

        var cycleResults = new List<AgentResult>();

        try
        {
            // ================================================================
            // STAGE 1: PLAN
            // ================================================================
            
            var planResult = await ExecuteStageAsync("Plan", _planner, intent, cancellationToken);
            cycleResults.Add(planResult);

            if (!planResult.Success)
            {
                return CreateCycleResult(intent, cycleResults, "Failed at Plan stage");
            }

            // ================================================================
            // STAGE 2: MAKE
            // ================================================================
            
            var makeResult = await ExecuteStageAsync("Make", _maker, intent, cancellationToken);
            cycleResults.Add(makeResult);

            if (!makeResult.Success)
            {
                return CreateCycleResult(intent, cycleResults, "Failed at Make stage");
            }

            // ================================================================
            // STAGE 3: CHECK
            // ================================================================
            
            var checkResult = await ExecuteStageAsync("Check", _checker, intent, cancellationToken);
            cycleResults.Add(checkResult);

            // ================================================================
            // STAGE 4: REFLECT (if Check failed)
            // ================================================================
            
            if (!checkResult.Success)
            {
                _logger.LogWarning("ORCHESTRATOR: Check failed for Intent {IntentId}, invoking Reflector", intent.Id);
                
                var reflectResult = await ExecuteStageAsync("Reflect", _reflector, intent, cancellationToken);
                cycleResults.Add(reflectResult);

                return CreateCycleResult(intent, cycleResults, "Cycle completed with reflection");
            }

            // ================================================================
            // STAGE 5: OPTIMIZE (if Check passed)
            // ================================================================
            
            _logger.LogInformation("ORCHESTRATOR: Check passed for Intent {IntentId}, invoking Optimizer", intent.Id);
            
            var optimizeResult = await ExecuteStageAsync("Optimize", _optimizer, intent, cancellationToken);
            cycleResults.Add(optimizeResult);

            return CreateCycleResult(intent, cycleResults, "Cycle completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ORCHESTRATOR: Critical error in cycle for Intent {IntentId}", intent.Id);

            return new AgentResult
            {
                Success = false,
                Stage = "Orchestrate",
                IntentId = intent.Id,
                Error = ex.Message,
                Metadata = new Dictionary<string, object>
                {
                    ["CycleResults"] = cycleResults
                }
            };
        }
    }

    // ====================================================================
    // HELPER METHODS
    // ====================================================================

    private async Task<AgentResult> ExecuteStageAsync(
        string stage,
        AgentBase agent,
        Intent intent,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("ORCHESTRATOR: Executing stage {Stage} for Intent {IntentId}", stage, intent.Id);

        // Create cycle record
        var cycle = new Cycle
        {
            Stage = stage,
            Status = "InProgress",
            IntentId = intent.Id,
            Timestamp = DateTime.UtcNow
        };

        await _unitOfWork.Repository<Cycle>().AddAsync(cycle, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        try
        {
            // Execute agent
            var result = await agent.ExecuteAsync(intent, cancellationToken);

            // Update cycle with result
            if (result.Success)
            {
                cycle.Complete(new Dictionary<string, object>
                {
                    ["output"] = result.Output ?? "{}",
                    ["metadata"] = result.Metadata ?? new Dictionary<string, object>()
                });
            }
            else
            {
                cycle.Fail(result.Error ?? "Unknown error");
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("ORCHESTRATOR: Stage {Stage} completed for Intent {IntentId}. Success: {Success}", 
                stage, intent.Id, result.Success);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ORCHESTRATOR: Stage {Stage} failed for Intent {IntentId}", stage, intent.Id);

            cycle.Fail($"Exception in {stage} stage", ex);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new AgentResult
            {
                Success = false,
                Stage = stage,
                IntentId = intent.Id,
                Error = ex.Message
            };
        }
    }

    private AgentResult CreateCycleResult(Intent intent, List<AgentResult> cycleResults, string message)
    {
        var success = cycleResults.All(r => r.Success);

        return new AgentResult
        {
            Success = success,
            Stage = "Orchestrate",
            IntentId = intent.Id,
            Output = JsonSerializer.Serialize(new
            {
                message,
                stages = cycleResults.Select(r => new
                {
                    r.Stage,
                    r.Success,
                    r.Error
                }).ToList()
            }),
            Metadata = new Dictionary<string, object>
            {
                ["CycleResults"] = cycleResults,
                ["TotalStages"] = cycleResults.Count,
                ["SuccessfulStages"] = cycleResults.Count(r => r.Success)
            }
        };
    }
}
