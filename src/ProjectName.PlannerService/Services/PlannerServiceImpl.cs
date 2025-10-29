using Grpc.Core;
using ProjectName.Common;

namespace ProjectName.PlannerService.Services;

public class PlannerServiceImpl :  Planner.PlannerBase
{
    public override Task<PlanResponse> Plan(PlanRequest request, ServerCallContext context)
    {
        // implement logic
        return Task.FromResult(new PlanResponse
        {
            Prompt = new PromptDefinition { Status = "finalized", Content = "..." },
            Plan = new StructuredOutput { Format = "json", ReadyFor = "maker" },
            Outcome = new Outcome { Status = Outcome.Types.Status.Success, Reason = "ok" }
        });
    }
}