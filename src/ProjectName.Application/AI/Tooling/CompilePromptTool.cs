using Microsoft.Extensions.Logging;
using ProjectName.Application.Services;
using ProjectName.Domain.Entities;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace ProjectName.Application.AI.Tooling
{
 public class CompilePromptTool : IAgentTool
 {
 private readonly PromptCompiler _compiler;
 private readonly ILogger<CompilePromptTool> _logger;
 private readonly ProjectName.Domain.Interfaces.IUnitOfWork _uow;

 public CompilePromptTool(PromptCompiler compiler, ProjectName.Domain.Interfaces.IUnitOfWork uow, ILogger<CompilePromptTool> logger)
 {
 _compiler = compiler;
 _uow = uow;
 _logger = logger;
 }

 public async Task<string> ExecuteAsync(JsonElement args, CancellationToken ct = default)
 {
 // Expect args: { "intentId": "guid" }
 try
 {
 if (!args.TryGetProperty("intentId", out var intentIdProp))
 {
 return JsonSerializer.Serialize(new { error = "missing intentId" });
 }
 var intentId = intentIdProp.GetGuid();
 var intent = await _uow.Repository<Intent>().GetByIdAsync(intentId, ct);
 if (intent == null)
 {
 return JsonSerializer.Serialize(new { error = "intent not found" });
 }
 var persona = (await _uow.Repository<Persona>().FindAsync(p => p.Role == "Planner", ct)).FirstOrDefault();
 var context = (await _uow.Repository<Context>().FindAsync(c => c.IntentId == intent.Id, ct)).FirstOrDefault();
 var format = (await _uow.Repository<Format>().FindAsync(f => f.IntentId == intent.Id, ct)).FirstOrDefault();
 var constraint = (await _uow.Repository<Constraint>().FindAsync(c => c.IntentId == intent.Id, ct)).FirstOrDefault();

 var mdc = _compiler.Compile(persona, intent, context, format, constraint);
 return JsonSerializer.Serialize(new { mdc = mdc });
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "CompilePromptTool failed");
 return JsonSerializer.Serialize(new { error = ex.Message });
 }
 }
 }
}
