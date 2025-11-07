using Microsoft.SemanticKernel;
using ProjectName.CheckerService;

namespace ProjectName.Application.Agents;

public class CheckerAgent : IAgent<CheckRequest, CheckResponse>
{
    private readonly Kernel _kernel;

    public CheckerAgent(Kernel kernel) => _kernel = kernel;

    public async Task<CheckResponse> ExecuteAsync(CheckRequest request, CancellationToken ct = default)
    {
        var function = _kernel.CreateFunctionFromPrompt(@"You are the Checker in PMCR-O. Validate artifacts against constraints and return a CheckResponse.");

        var result = await _kernel.InvokeAsync(function, new()
        {
            ["entity"] = request.Entity,
            ["meta"] = request.Meta,
            ["context"] = request.Context,
            ["artifacts"] = string.Join("\n", request.Artifacts)
        }, ct);

        return CheckResponse.Parser.ParseJson(result.ToString());
    }
}
