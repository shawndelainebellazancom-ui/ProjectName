// src/ProjectName.OrchestrationApi/Controllers/CognitiveController.cs
using Microsoft.AspNetCore.Mvc;
using ProjectName.Domain.ValueObjects;
using ProjectName.OrchestratorService;
using Grpc.Net.Client;
using System.Text.Json;

namespace ProjectName.OrchestrationApi.Controllers;

[ApiController]
[Route("api/cognitive")]
public class CognitiveController : ControllerBase
{
    private readonly IContinuationService _continuationService;
    private readonly Orchestrator.OrchestratorClient _orchestratorClient;
    private readonly ILogger<CognitiveController> _logger;

    public CognitiveController(
        IContinuationService continuationService,
        Orchestrator.OrchestratorClient orchestratorClient,
        ILogger<CognitiveController> logger)
    {
        _continuationService = continuationService;
        _orchestratorClient = orchestratorClient;
        _logger = logger;
    }

    /// <summary>
    /// Continue the cognitive loop with a continuation token (meta-prompting)
    /// </summary>
    [HttpPost("continue")]
    [ProducesResponseType(typeof(ContinuationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContinuationResponse>> Continue(
        [FromBody] ContinuationRequest request,
        CancellationToken ct)
    {
        try
        {
            // Validate and execute continuation
            var newCycleId = await _continuationService.ExecuteContinuationAsync(request.Token, ct);

            // Trigger orchestrator for the new cycle
            var token = ContinuationToken.FromJwt(
                request.Token, 
                HttpContext.RequestServices.GetRequiredService<IConfiguration>()["Pmcro:JwtSecret"]!);

            var runCycleRequest = new RunCycleRequest
            {
                Entity = newCycleId.ToString(),
                Goal = $"Execute meta^{token.MetaLevel} cycle",
                Context = JsonSerializer.Serialize(token.NextSeed.Context),
                Meta = new RunCycleRequest.Types.Meta
                {
                    OrchestratorId = "continuation-orchestrator",
                    Source = $"meta-{token.MetaLevel}",
                    Priority = token.MetaLevel
                }
            };

            var runCycleResponse = await _orchestratorClient.RunCycleAsync(runCycleRequest, cancellationToken: ct);

            return Ok(new ContinuationResponse
            {
                NewCycleId = newCycleId,
                MetaLevel = token.MetaLevel,
                Status = runCycleResponse.Outcome.Status.ToString(),
                Message = $"Continuation executed successfully. New cycle: {newCycleId}",
                ProposalSummary = new
                {
                    OrchestratorId = runCycleResponse.Proposal.OrchestratorId,
                    Outcome = runCycleResponse.Proposal.Outcome.Reason,
                    TracesCount = runCycleResponse.Traces.Count
                }
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized continuation attempt");
            return Unauthorized(new { error = "Invalid or expired continuation token" });
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("escalation"))
        {
            _logger.LogWarning(ex, "Human escalation required");
            return BadRequest(new { error = ex.Message, requiresHumanIntervention = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Continuation execution failed");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Genesis endpoint: Bootstrap a new cognitive loop from an intent
    /// </summary>
    [HttpPost("genesis")]
    [ProducesResponseType(typeof(GenesisResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GenesisResponse>> Genesis(
        [FromBody] GenesisRequest request,
        CancellationToken ct)
    {
        try
        {
            var runCycleRequest = new RunCycleRequest
            {
                Entity = request.PromptId.ToString(),
                Goal = request.Goal,
                Context = JsonSerializer.Serialize(request.Context ?? new Dictionary<string, object>()),
                Meta = new RunCycleRequest.Types.Meta
                {
                    OrchestratorId = "genesis-orchestrator",
                    Source = "genesis",
                    Priority = 0
                }
            };

            var response = await _orchestratorClient.RunCycleAsync(runCycleRequest, cancellationToken: ct);

            // Parse the first cycle ID from the response
            var proposalJson = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(response.Proposal.ToString());
            
            return Ok(new GenesisResponse
            {
                InitialCycleId = Guid.Parse(proposalJson!["orchestrator_id"].GetString()!),
                Status = response.Outcome.Status.ToString(),
                Message = "Genesis cycle initiated",
                TraceCount = response.Traces.Count
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Genesis execution failed");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Check the status of a cognitive cycle and get continuation token if available
    /// </summary>
    [HttpGet("status/{cycleId}")]
    [ProducesResponseType(typeof(CycleStatusResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CycleStatusResponse>> GetStatus(Guid cycleId, CancellationToken ct)
    {
        // This would query the Cycle repository
        // Simplified for demonstration
        return Ok(new CycleStatusResponse
        {
            CycleId = cycleId,
            Status = "Completed",
            HasContinuation = true,
            MetaLevel = 1
        });
    }
}

// Request/Response DTOs
public record ContinuationRequest
{
    public required string Token { get; init; }
}

public record ContinuationResponse
{
    public required Guid NewCycleId { get; init; }
    public required int MetaLevel { get; init; }
    public required string Status { get; init; }
    public required string Message { get; init; }
    public object? ProposalSummary { get; init; }
}

public record GenesisRequest
{
    public required Guid PromptId { get; init; }
    public required string Goal { get; init; }
    public Dictionary<string, object>? Context { get; init; }
}

public record GenesisResponse
{
    public required Guid InitialCycleId { get; init; }
    public required string Status { get; init; }
    public required string Message { get; init; }
    public int TraceCount { get; init; }
}

public record CycleStatusResponse
{
    public required Guid CycleId { get; init; }
    public required string Status { get; init; }
    public required bool HasContinuation { get; init; }
    public required int MetaLevel { get; init; }
    public string? ContinuationToken { get; init; }
}
