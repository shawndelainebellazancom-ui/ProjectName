using Microsoft.Extensions.Logging;
using ProjectName.Domain.Entities;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace ProjectName.Application.AI.Tooling
{
 public class SaveThoughtTool : IAgentTool
 {
 private readonly ProjectName.Domain.Interfaces.IUnitOfWork _uow;
 private readonly ILogger<SaveThoughtTool> _logger;

 public SaveThoughtTool(ProjectName.Domain.Interfaces.IUnitOfWork uow, ILogger<SaveThoughtTool> logger)
 {
 _uow = uow;
 _logger = logger;
 }

 public async Task<string> ExecuteAsync(JsonElement args, CancellationToken ct = default)
 {
 try
 {
 // Expect args: { "intentId":"guid", "content":"...", "stage":"Plan" }
 var intentId = args.GetProperty("intentId").GetGuid();
 var content = args.GetProperty("content").GetString() ?? string.Empty;
 var stage = args.TryGetProperty("stage", out var s) ? s.GetString() : "Plan";

 var thought = new Thought
 {
 Id = Guid.NewGuid(),
 Model = "ChainOfThought",
 Outcome = null,
 PersonaId = null,
 IntentId = intentId,
 StepsJson = JsonSerializer.Serialize(new[] { content }),
 BranchesJson = JsonSerializer.Serialize(Array.Empty<object>()),
 CreatedAt = DateTime.UtcNow,
 UpdatedAt = DateTime.UtcNow,
 IsActive = true,
 IsDeleted = false
 };

 await _uow.Repository<Thought>().AddAsync(thought, ct);
 await _uow.SaveChangesAsync(ct);

 return JsonSerializer.Serialize(new { success = true, thoughtId = thought.Id });
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "SaveThoughtTool failed");
 return JsonSerializer.Serialize(new { error = ex.Message });
 }
 }
 }
}
