using Microsoft.SemanticKernel;
using ProjectName.OrchestratorService;

namespace ProjectName.Application.Agents;

public class OrchestratorAgent : IAgent<RunCycleRequest, RunCycleResponse>
{
    private readonly Kernel _kernel;

    public OrchestratorAgent(Kernel kernel) => _kernel = kernel;

    public async Task<RunCycleResponse> ExecuteAsync(RunCycleRequest request, CancellationToken ct = default)
    {
        var function = _kernel.CreateFunctionFromPrompt(@"You are the Orchestrator in PMCR-O. Coordinate planner, maker, checker, reflector, and optimizer to produce a RunCycleResponse.");

        var result = await _kernel.InvokeAsync(function, new()
        {
            ["entity"] = request.Entity,
            ["meta"] = request.Meta?.OrchestratorId ?? string.Empty,
            ["context"] = request.Context,
            ["strategies"] = request.Strategies,
            ["capabilities"] = request.Capabilities,
            ["goal"] = request.Goal
        }, ct);

        return RunCycleResponse.Parser.ParseJson(result.ToString());
    }
}
