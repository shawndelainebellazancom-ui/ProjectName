using System.Threading;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using ProjectName.PlannerService;

namespace ProjectName.Application.Agents;

public class PlannerAgent : IAgent<PlanRequest, PlanResponse>
{
    private readonly Kernel _kernel;

    public PlannerAgent(Kernel kernel) => _kernel = kernel;

    public async Task<PlanResponse> ExecuteAsync(PlanRequest request, CancellationToken ct = default)
    {
        var function = _kernel.CreateFunctionFromPrompt(@"
You are the Planner in PMCR-O. Given a prompt id, fetch or interpret the prompt and produce a plan JSON matching PlanResponse.
");

        var result = await _kernel.InvokeAsync(function, new()
        {
            ["prompt_id"] = request.PromptId
        }, ct);

        return PlanResponse.Parser.ParseJson(result.ToString());
    }

    // Backwards-compatible overload used by some service wiring
    public async Task<PlanResponse> ExecuteAsync(System.Guid promptId, CancellationToken ct = default)
    {
        var req = new PlanRequest { PromptId = promptId.ToString() };
        return await ExecuteAsync(req, ct);
    }
}