using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using ProjectName.PlannerService;

namespace ProjectName.OrchestrationApi.Controllers;

[ApiController]
[Route("api/planner")]
public class PlannerProxyController : ControllerBase
{
    private readonly Planner.PlannerClient _plannerClient;
    private readonly ILogger<PlannerProxyController> _logger;

    public PlannerProxyController(Planner.PlannerClient plannerClient, ILogger<PlannerProxyController> logger)
    {
        _plannerClient = plannerClient;
        _logger = logger;
    }

    // POST api/planner/plan/{promptId}
    [HttpPost("plan/{promptId}")]
    public async Task<IActionResult> Plan(string promptId)
    {
        try
        {
            var req = new PlanRequest { PromptId = promptId };
            var resp = await _plannerClient.PlanAsync(req);
            return Ok(new { status = resp.Status, reason = resp.Reason, plan = resp.Plan });
        }
        catch (RpcException rpcEx)
        {
            _logger.LogError(rpcEx, "gRPC call to Planner failed for {PromptId}", promptId);
            return StatusCode(StatusCodes.Status502BadGateway, new { error = rpcEx.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Planner proxy error for {PromptId}", promptId);
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
        }
    }
}
