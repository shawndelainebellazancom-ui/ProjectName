using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProjectName.Application.Agents;

namespace ProjectName.PlannerService.Services;

public class PlannerServiceImpl : Planner.PlannerBase
{
    private readonly PlannerAgent _planner;
    private readonly ILogger<PlannerServiceImpl> _logger;

    public PlannerServiceImpl(PlannerAgent planner, ILogger<PlannerServiceImpl> logger)
    {
        _planner = planner;
        _logger = logger;
    }

    public override async Task<PlanResponse> Plan(PlanRequest request, ServerCallContext context)
    {
        try
        {
            var promptId = Guid.Parse(request.PromptId);
            var planResponse = await _planner.ExecuteAsync(promptId, context.CancellationToken);

            return new PlanResponse
            {
                Plan = planResponse?.Plan ?? string.Empty,
                Status = planResponse?.Status ?? "Success",
                Reason = planResponse?.Reason ?? "Plan generated"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Planner failed for {PromptId}", request.PromptId);
            return new PlanResponse
            {
                Plan = "{}",
                Status = "Failed",
                Reason = ex.Message
            };
        }
    }
}
