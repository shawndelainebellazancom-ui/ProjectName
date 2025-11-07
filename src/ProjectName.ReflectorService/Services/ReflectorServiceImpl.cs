using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProjectName.Application.Agents;

namespace ProjectName.ReflectorService.Services;

public class ReflectorServiceImpl : Reflector.ReflectorBase
{
    private readonly ReflectorAgent _reflector;
    private readonly ILogger<ReflectorServiceImpl> _logger;

    public ReflectorServiceImpl(ReflectorAgent reflector, ILogger<ReflectorServiceImpl> logger)
    {
        _reflector = reflector;
        _logger = logger;
    }

    public override async Task<ReflectResponse> Reflect(ReflectRequest request, ServerCallContext context)
    {
        try
        {
            var resp = await _reflector.ExecuteAsync(request, context.CancellationToken);
            var outResp = new ReflectResponse
            {
                Result = resp?.Result ?? string.Empty,
                NextGoal = resp?.NextGoal ?? string.Empty
            };

            if (resp?.Outcome != null)
            {
                outResp.Outcome = resp.Outcome;
            }

            return outResp;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Reflector failed");
            return new ReflectResponse { Result = string.Empty, NextGoal = string.Empty };
        }
    }
}
