using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProjectName.Application.Agents;

namespace ProjectName.MakerService.Services;

public class MakerServiceImpl : Maker.MakerBase
{
    private readonly MakerAgent _maker;
    private readonly ILogger<MakerServiceImpl> _logger;

    public MakerServiceImpl(MakerAgent maker, ILogger<MakerServiceImpl> logger)
    {
        _maker = maker;
        _logger = logger;
    }

    public override async Task<MakeResponse> Make(MakeRequest request, ServerCallContext context)
    {
        try
        {
            var resp = await _maker.ExecuteAsync(request, context.CancellationToken);
            var outResp = new MakeResponse
            {
                Status = resp?.Status ?? "Success",
                Reason = resp?.Reason ?? "Made"
            };

            if (resp?.Artifacts != null)
            {
                outResp.Artifacts.AddRange(resp.Artifacts);
            }

            return outResp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Maker failed");
            return new MakeResponse { Status = "Failed", Reason = ex.Message };
        }
    }
}
