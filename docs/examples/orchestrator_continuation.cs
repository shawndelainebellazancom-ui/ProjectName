// src/ProjectName.OrchestratorService/Services/OrchestratorServiceImpl.cs
using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProjectName.CheckerService;
using ProjectName.MakerService;
using ProjectName.PlannerService;
using ProjectName.ReflectorService;
using ProjectName.OrchestratorService;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.ValueObjects;
using System.Text.Json;

namespace ProjectName.OrchestratorService.Services;

public class OrchestratorServiceImpl : Orchestrator.OrchestratorBase
{
    private readonly Planner.PlannerClient _planner;
    private readonly Maker.MakerClient _maker;
    private readonly Checker.CheckerClient _checker;
    private readonly Reflector.ReflectorClient _reflector;
    private readonly IUnitOfWork _uow;
    private readonly IContinuationService _continuationService;
    private readonly ILogger<OrchestratorServiceImpl> _logger;

    public OrchestratorServiceImpl(
        Planner.PlannerClient planner,
        Maker.MakerClient maker,
        Checker.CheckerClient checker,
        Reflector.ReflectorClient reflector,
        IUnitOfWork uow,
        IContinuationService continuationService,
        ILogger<OrchestratorServiceImpl> logger)
    {
        _planner = planner;
        _maker = maker;
        _checker = checker;
        _reflector = reflector;
        _uow = uow;
        _continuationService = continuationService;
        _logger = logger;
    }

    public override async Task<RunCycleResponse> RunCycle(RunCycleRequest request, ServerCallContext context)
    {
        var callOptions = new CallOptions(
            deadline: DateTime.UtcNow.AddMinutes(2),
            cancellationToken: context.CancellationToken);

        // 1. Plan
        var planResp = await _planner.PlanAsync(
            new PlanRequest { PromptId = request.Entity },
            callOptions);

        // 2. Make
        var makeResp = await _maker.MakeAsync(new MakeRequest
        {
            Entity = request.Entity,
            Meta = JsonSerializer.Serialize(request.Meta),
            Plan = planResp.Plan,
            Context = request.Context
        }, callOptions);

        // 3. Check
        var checkReq = new CheckRequest
        {
            Entity = request.Entity,
            Meta = JsonSerializer.Serialize(request.Meta),
            Context = request.Context
        };
        checkReq.Artifacts.AddRange(makeResp.Artifacts);

        var checkResp = await _checker.CheckAsync(checkReq, callOptions);

        // 4. Reflect
        var reflectResp = await _reflector.ReflectAsync(new ReflectRequest
        {
            Entity = request.Entity,
            Meta = JsonSerializer.Serialize(request.Meta),
            Context = request.Context,
            Check = checkResp.Result
        }, callOptions);

        // Persist orchestration cycle summary
        var cycle = await PersistCycleAsync(request, planResp, makeResp, checkResp, reflectResp, context.CancellationToken);

        // CRITICAL: AUTO-CONTINUATION LOGIC
        // If Check failed, generate continuation token for meta^1 prompt
        if (checkResp.Status == "Failed" || checkResp.Status == "Locked")
        {
            _logger.LogWarning(
                "Cycle {CycleId} locked/failed. Generating continuation token for meta-prompt.",
                cycle.Id);

            try
            {
                // Reflector should have generated a corrective .mdc prompt
                var metaMdcContent = await GenerateMetaPromptAsync(
                    cycle, 
                    checkResp.Result, 
                    reflectResp.Result,
                    context.CancellationToken);

                var continuationToken = await _continuationService.CreateContinuationAsync(
                    cycle.Id,
                    "Planner", // Re-target the Planner for meta^1 correction
                    metaMdcContent,
                    context.CancellationToken);

                cycle.Metadata["continuation_token"] = continuationToken.ToJwt(
                    Environment.GetEnvironmentVariable("PMCRO_JWT_SECRET") 
                        ?? throw new InvalidOperationException("PMCRO_JWT_SECRET not set"));
                
                _uow.Repository<Cycle>().Update(cycle);
                await _uow.SaveChangesAsync(context.CancellationToken);

                _logger.LogInformation(
                    "Continuation token generated for cycle {CycleId}. Meta level: {MetaLevel}",
                    cycle.Id, continuationToken.MetaLevel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate continuation token for cycle {CycleId}", cycle.Id);
            }
        }

        // Assemble response
        var proposal = new Proposal
        {
            OrchestratorId = request.Meta?.OrchestratorId ?? "orch-default",
            Planner = JsonSerializer.Serialize(planResp),
            Maker = JsonSerializer.Serialize(makeResp),
            Checker = JsonSerializer.Serialize(checkResp),
            Reflector = JsonSerializer.Serialize(reflectResp),
            Outcome = new Proposal.Types.Outcome
            {
                Status = checkResp.Status == "Success" 
                    ? Proposal.Types.Outcome.Types.Status.Success 
                    : Proposal.Types.Outcome.Types.Status.Locked,
                Reason = checkResp.Status == "Success" 
                    ? "Cycle completed successfully" 
                    : $"Cycle locked: {checkResp.Result}"
            }
        };

        var response = new RunCycleResponse
        {
            Proposal = proposal,
            Outcome = proposal.Outcome
        };
        response.Traces.AddRange(planResp.Traces);
        response.Traces.AddRange(makeResp.Traces);
        response.Traces.AddRange(checkResp.Traces);
        response.Traces.AddRange(reflectResp.Traces);

        return response;
    }

    private async Task<Cycle> PersistCycleAsync(
        RunCycleRequest request,
        PlanResponse planResp,
        MakeResponse makeResp,
        CheckResponse checkResp,
        ReflectResponse reflectResp,
        CancellationToken ct)
    {
        try
        {
            Guid? promptId = Guid.TryParse(request.Entity, out var pid) ? pid : null;

            var output = new Dictionary<string, object>
            {
                ["plan"] = planResp.Plan,
                ["artifacts"] = makeResp.Artifacts.ToArray(),
                ["check"] = checkResp.Result,
                ["reflection"] = reflectResp.Result
            };

            var cycle = new Cycle
            {
                Stage = "Orchestrate",
                Status = checkResp.Status == "Success" ? "Completed" : "Locked",
                PromptId = promptId,
                IntentId = promptId.HasValue
                    ? (await _uow.Repository<Prompt>().GetByIdAsync(promptId.Value, ct))?.IntentId ?? Guid.Empty
                    : Guid.Empty,
                Input = new Dictionary<string, object>
                {
                    ["goal"] = request.Goal,
                    ["context"] = request.Context,
                    ["meta"] = request.Meta?.OrchestratorId ?? "orch-default"
                },
                Output = output
            };

            if (checkResp.Status != "Success")
            {
                cycle.Lock($"Check failed: {checkResp.Result}");
            }
            else
            {
                cycle.Complete(output);
            }

            await _uow.Repository<Cycle>().AddAsync(cycle, ct);
            await _uow.SaveChangesAsync(ct);

            return cycle;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PersistCycle failed for entity {Entity}", request.Entity);
            throw;
        }
    }

    private async Task<string> GenerateMetaPromptAsync(
        Cycle cycle,
        string checkResult,
        string reflectionResult,
        CancellationToken ct)
    {
        // In production: This would call an AI model to generate a sophisticated meta-prompt
        // For now, use a template-based approach

        var intent = await _uow.Repository<Intent>().GetByIdAsync(cycle.IntentId, ct);
        var metaLevel = await _continuationService.GetCurrentMetaLevelAsync(cycle.IntentId, ct) + 1;

        var metaMdc = $@"@self_reference {{
  state: ""I am reflecting on cycle {cycle.Id} failure. Meta level {metaLevel}.""
}}
@persona {{
  role: ""Root Cause Analyst"",
  expertise: [""error diagnosis"", ""corrective planning"", ""meta-cognition""],
  voice: ""Analytical and solution-focused""
}}
@intent {{
  goal: ""Resolve the failure in cycle {cycle.Id} and generate a corrective plan"",
  scope: ""Full diagnostic and replanning"",
  level: ""Meta""
}}
@context {{
  background: ""Original intent: {intent?.Goal}"",
  environment: ""Check failed with: {checkResult}"",
  constraints: [""Must address root cause"", ""Must prevent recurrence""]
}}
@format {{
  schema: ""json"",
  rules: [""Output a corrective plan"", ""Include specific fixes"", ""Explain the root cause""]
}}
@constraints {{
  boundaries: [""Must be executable"", ""Must align with PMCR-O principles""],
  requirements: [""Identify root cause"", ""Propose concrete solution""]
}}
@thought {{
  model: ""ChainOfThought"",
  steps: [
    ""Parse check failure details"",
    ""Analyze reflection insights: {reflectionResult}"",
    ""Identify root cause"",
    ""Design corrective approach"",
    ""Generate new plan that addresses the issue""
  ]
}}";

        return metaMdc;
    }
}
