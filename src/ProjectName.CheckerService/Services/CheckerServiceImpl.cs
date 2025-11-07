using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProjectName.Application.Agents;

namespace ProjectName.CheckerService.Services;

public class CheckerServiceImpl : Checker.CheckerBase
{
    private readonly CheckerAgent _checker;
    private readonly ILogger<CheckerServiceImpl> _logger;

    public CheckerServiceImpl(CheckerAgent checker, ILogger<CheckerServiceImpl> logger)
    {
        _checker = checker;
        _logger = logger;
    }

    public override async Task<CheckResponse> Check(CheckRequest request, ServerCallContext context)
    {
        try
        {
            var resp = await _checker.ExecuteAsync(request, context.CancellationToken);
            return new CheckResponse
            {
                Result = resp?.Result ?? string.Empty,
                Status = resp?.Status ?? "Success",
                Reason = resp?.Reason ?? "Checked"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Checker failed");
            return new CheckResponse { Status = "Failed", Reason = ex.Message };
        }
    }
}
