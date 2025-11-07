using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectName.PlannerService;
using ProjectName.MakerService;
using ProjectName.CheckerService;
using ProjectName.ReflectorService;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;
using Grpc.Core;
using System.Text.Json;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectName.OrchestratorService.Services
{
 public class OrchestrationLoopService : BackgroundService
 {
 private readonly ILogger<OrchestrationLoopService> _logger;
 private readonly Planner.PlannerClient _planner;
 private readonly Maker.MakerClient _maker;
 private readonly Checker.CheckerClient _checker;
 private readonly Reflector.ReflectorClient _reflector;
 private readonly IServiceProvider _services;

 public OrchestrationLoopService(
 ILogger<OrchestrationLoopService> logger,
 Planner.PlannerClient planner,
 Maker.MakerClient maker,
 Checker.CheckerClient checker,
 Reflector.ReflectorClient reflector,
 IServiceProvider services)
 {
 _logger = logger;
 _planner = planner;
 _maker = maker;
 _checker = checker;
 _reflector = reflector;
 _services = services;
 }

 protected override async Task ExecuteAsync(CancellationToken stoppingToken)
 {
 _logger.LogInformation("Orchestration loop started");
 while (!stoppingToken.IsCancellationRequested)
 {
 try
 {
 // Create a scope per loop iteration to resolve scoped services
 using var scope = _services.CreateScope();
 var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

 // Query DB for pending prompts / intents to run
 var pending = await uow.Repository<Prompt>().FindAsync(p => p.ExecutionCount ==0, stoppingToken);
 foreach (var prompt in pending)
 {
 _logger.LogInformation("Running cycle for prompt {PromptId}", prompt.Id);

 var planResp = await _planner.PlanAsync(new PlanRequest { PromptId = prompt.Id.ToString() });
 var makeResp = await _maker.MakeAsync(new MakeRequest { Entity = prompt.Id.ToString(), Plan = planResp.Plan });
 var checkResp = await _checker.CheckAsync(new CheckRequest { Entity = prompt.Id.ToString() });
 var reflectResp = await _reflector.ReflectAsync(new ReflectRequest { Entity = prompt.Id.ToString(), Check = checkResp.Result });

 // Persist cycle summary
 var cycle = new Cycle
 {
 Stage = "Orchestrate",
 Status = "Completed",
 PromptId = prompt.Id,
 IntentId = prompt.IntentId,
 Input = new Dictionary<string, object> { ["goal"] = prompt.Intent?.Goal ?? string.Empty },
 Output = new Dictionary<string, object>
 {
 ["plan"] = planResp.Plan,
 ["artifacts"] = makeResp.Artifacts,
 ["check"] = checkResp.Result,
 ["reflection"] = reflectResp.Result
 }
 };

 await uow.Repository<Cycle>().AddAsync(cycle, stoppingToken);
 await uow.SaveChangesAsync(stoppingToken);

 // mark prompt executed
 prompt.MarkExecuted();
 uow.Repository<Prompt>().Update(prompt);
 await uow.SaveChangesAsync(stoppingToken);
 }
 }
 catch (RpcException rpcEx)
 {
 _logger.LogError(rpcEx, "gRPC call failed during orchestration loop");
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Orchestration loop error");
 }

 await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
 }
 }
 }
}
