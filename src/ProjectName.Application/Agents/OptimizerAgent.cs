using Microsoft.SemanticKernel;
using ProjectName.ReflectorService;

namespace ProjectName.Application.Agents;

public class OptimizerAgent : IAgent<ReflectRequest, ReflectResponse>
{
    private readonly Kernel _kernel;

    public OptimizerAgent(Kernel kernel) => _kernel = kernel;

    public async Task<ReflectResponse> ExecuteAsync(ReflectRequest request, CancellationToken ct = default)
    {
        var function = _kernel.CreateFunctionFromPrompt(@"You are the Optimizer in PMCR-O. Improve the artifacts and propose optimizations.");

        var result = await _kernel.InvokeAsync(function, new()
        {
            ["entity"] = request.Entity,
            ["meta"] = request.Meta,
            ["context"] = request.Context,
            ["check"] = request.Check
        }, ct);

        return ReflectResponse.Parser.ParseJson(result.ToString());
    }
}
