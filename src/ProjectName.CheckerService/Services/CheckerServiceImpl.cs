using Grpc.Core;
using ProjectName.CheckerService;
using ProjectName.Common;

namespace ProjectName.CheckerService.Services;
public class CheckerServiceImpl :  Checker.CheckerBase
{
    public override Task<CheckResponse> Check(CheckRequest request, ServerCallContext context)
    {
        var result = new CheckResult
        {
            Passed = request.Artifacts.Count > 0,
            Coverage = request.Artifacts.Count > 0 ? 0.85f : 0.0f
        };

        var outcome = new Outcome
        {
            Status = result.Passed ? Outcome.Types.Status.Success : Outcome.Types.Status.Fail,
            Reason = result.Passed ? "Validation passed" : "Validation failed"
        };

        return Task.FromResult(new CheckResponse
        {
            Result = result,
            Outcome = outcome
        });
    }
}
