using Grpc.Core;
using ProjectName.CheckerService;
using ProjectName.Common;
using ProjectName.MakerService;
using ProjectName.PlannerService;
using ProjectName.ReflectorService;

namespace ProjectName.OrchestratorService.Services;
public class OrchestratorServiceImpl : Orchestrator.OrchestratorBase
{
    private readonly Planner.PlannerClient _planner;
    private readonly Maker.MakerClient _maker;
    private readonly Checker.CheckerClient _checker;
    private readonly Reflector.ReflectorClient _reflector;

    public OrchestratorServiceImpl(
        Planner.PlannerClient planner,
        Maker.MakerClient maker,
        Checker.CheckerClient checker,
        Reflector.ReflectorClient reflector)
    {
        _planner = planner;
        _maker = maker;
        _checker = checker;
        _reflector = reflector;
    }

    public override async Task<RunCycleResponse> RunCycle(RunCycleRequest request, ServerCallContext context)
    {
        // 1. Planner
        var planResp = await _planner.PlanAsync(new PlanRequest
        {
            Entity = request.Entity,
            Meta = request.Meta,
            Context = request.Context,
            Strategies = request.Strategies,
            Capabilities = request.Capabilities,
            Goal = request.Goal
        });

        // 2. Maker
        var makeResp = await _maker.MakeAsync(new MakeRequest
        {
            Entity = request.Entity,
            Meta = request.Meta,
            Plan = planResp.Plan,
            Context = request.Context
        });

        // 3. Checker
        var checkReq = new CheckRequest
        {
            Entity = request.Entity,
            Meta = request.Meta,
            Context = request.Context
        };
        checkReq.Artifacts.AddRange(makeResp.Artifacts);
        var checkResp = await _checker.CheckAsync(checkReq);

        // 4. Reflector
        var reflectResp = await _reflector.ReflectAsync(new ReflectRequest
        {
            Entity = request.Entity,
            Meta = request.Meta,
            Context = request.Context,
            Check = checkResp.Result
        });

        // Assemble proposal
        var proposal = new Proposal
        {
            OrchestratorId = request.Meta?.OrchestratorId ?? "orch-default",
            Planner = planResp,
            Maker = makeResp,
            Checker = checkResp,
            Reflector = reflectResp,
            Outcome = new Outcome
            {
                Status = Outcome.Types.Status.Success,
                Reason = "Cycle completed"
            }
        };

        var response = new RunCycleResponse
        {
            Proposal = proposal,
            Outcome = new Outcome
            {
                Status = Outcome.Types.Status.Success,
                Reason = "RunCycle succeeded"
            }
        };
        response.Traces.AddRange(planResp.Traces);
        response.Traces.AddRange(makeResp.Traces);
        response.Traces.AddRange(checkResp.Traces);
        response.Traces.AddRange(reflectResp.Traces);

        return response;
    }
}
