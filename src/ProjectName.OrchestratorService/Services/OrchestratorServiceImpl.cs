using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProjectName.CheckerService;
using ProjectName.MakerService;
using ProjectName.PlannerService;
using ProjectName.ReflectorService;
using ProjectName.OrchestratorService;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using System.Text.Json;

namespace ProjectName.OrchestratorService.Services;

public class OrchestratorServiceImpl : Orchestrator.OrchestratorBase
{
    private readonly Planner.PlannerClient _planner;
    private readonly Maker.MakerClient _maker;
    private readonly Checker.CheckerClient _checker;
    private readonly Reflector.ReflectorClient _reflector;
    private readonly IUnitOfWork _uow;
    private readonly ILogger<OrchestratorServiceImpl> _logger;

    public OrchestratorServiceImpl(
        Planner.PlannerClient planner,
        Maker.MakerClient maker,
        Checker.CheckerClient checker,
        Reflector.ReflectorClient reflector,
        IUnitOfWork uow,
        ILogger<OrchestratorServiceImpl> logger)
    {
        _planner = planner;
        _maker = maker;
        _checker = checker;
        _reflector = reflector;
        _uow = uow;
        _logger = logger;
    }

    public override async Task<RunCycleResponse> RunCycle(RunCycleRequest request, ServerCallContext context)
    {
        // 1. Plan
        var callOptions = new CallOptions(
            deadline: DateTime.UtcNow.AddMinutes(2),
            cancellationToken: context.CancellationToken);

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

        var checkResp = await _checker.CheckAsync(checkReq,
            callOptions);

        // 4. Reflect
        var reflectResp = await _reflector.ReflectAsync(new ReflectRequest
        {
            Entity = request.Entity,
            Meta = JsonSerializer.Serialize(request.Meta),
            Context = request.Context,
            Check = checkResp.Result
        }, callOptions);

        // Persist orchestration cycle summary
        await PersistCycleAsync(request, planResp, makeResp, checkResp, reflectResp, context.CancellationToken);

        // Assemble proposal (stringifying sub-responses keeps proto simple)
        var proposal = new Proposal
        {
            OrchestratorId = request.Meta?.OrchestratorId ?? "orch-default",
            Planner = JsonSerializer.Serialize(planResp),
            Maker = JsonSerializer.Serialize(makeResp),
            Checker = JsonSerializer.Serialize(checkResp),
            Reflector = JsonSerializer.Serialize(reflectResp),
            Outcome = new Proposal.Types.Outcome
            {
                Status = Proposal.Types.Outcome.Types.Status.Success,
                Reason = "Cycle completed"
            }
        };

        var response = new RunCycleResponse
        {
            Proposal = proposal,
            Outcome = new Proposal.Types.Outcome
            {
                Status = Proposal.Types.Outcome.Types.Status.Success,
                Reason = "RunCycle succeeded"
            }
        };
        response.Traces.AddRange(planResp.Traces);
        response.Traces.AddRange(makeResp.Traces);
        response.Traces.AddRange(checkResp.Traces);
        response.Traces.AddRange(reflectResp.Traces);

        return response;
    }

    private async Task PersistCycleAsync(
        RunCycleRequest request,
        PlanResponse planResp,
        MakeResponse makeResp,
        CheckResponse checkResp,
        ReflectResponse reflectResp,
        CancellationToken ct)
    {
        try
        {
            // Attempt to link PromptId if 'entity' is a Guid string
            Guid? promptId = Guid.TryParse(request.Entity, out var pid) ? pid : null;

            var output = new Dictionary<string, object>
            {
                ["plan"] = planResp.Plan,
                ["artifacts"] = makeResp.Artifacts,
                ["check"] = checkResp.Result,
                ["reflection"] = reflectResp.Result
            };

            var cycle = new Cycle
            {
                Stage = "Orchestrate",
                Status = "Completed",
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

            await _uow.Repository<Cycle>().AddAsync(cycle, ct);
            await _uow.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PersistCycle failed for entity {Entity}", request.Entity);
        }
    }
}
