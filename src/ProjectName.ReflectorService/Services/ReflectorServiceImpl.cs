using Grpc.Core;
using ProjectName.Common;
using ProjectName.ReflectorService;

namespace ProjectName.ReflectorService.Services;
public class ReflectorServiceImpl : Reflector.ReflectorBase
{
    public override Task<ReflectResponse> Reflect(ReflectRequest request, ServerCallContext context)
    {
        var passed = request.Check?.Passed ?? false;

        var nextGoal = passed
            ? "Advance to Maker with refined plan"
            : "Re-plan with explicit constraint coverage";

        var outcome = new Outcome
        {
            Status = Outcome.Types.Status.Success,
            Reason = "Reflection produced next intent"
        };

        return Task.FromResult(new ReflectResponse
        {
            NextGoal = nextGoal,
            Outcome = outcome
        });
    }
}
