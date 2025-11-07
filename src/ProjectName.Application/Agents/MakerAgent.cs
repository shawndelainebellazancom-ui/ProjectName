using Microsoft.SemanticKernel;
using ProjectName.MakerService;

namespace ProjectName.Application.Agents;

public class MakerAgent : IAgent<MakeRequest, MakeResponse>
{
    private readonly Kernel _kernel;

    public MakerAgent(Kernel kernel) => _kernel = kernel;

    public async Task<MakeResponse> ExecuteAsync(MakeRequest request, CancellationToken ct = default)
    {
        var function = _kernel.CreateFunctionFromPrompt(@"You are the Maker in PMCR-O. Given step and context, produce artifacts.");

        var result = await _kernel.InvokeAsync(function, new()
        {
            ["step"] = request.Entity,
            ["meta"] = request.Meta,
            ["plan"] = request.Plan,
            ["context"] = request.Context
        }, ct);

        return MakeResponse.Parser.ParseJson(result.ToString());
    }
}
