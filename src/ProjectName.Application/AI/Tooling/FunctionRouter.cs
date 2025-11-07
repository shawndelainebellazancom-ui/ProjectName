using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectName.Application.AI.Tooling
{
 public class FunctionRouter
 {
 private readonly CompilePromptTool _compilePromptTool;
 private readonly SaveThoughtTool _saveThoughtTool;
 private readonly ILogger<FunctionRouter> _logger;

 public FunctionRouter(CompilePromptTool compilePromptTool, SaveThoughtTool saveThoughtTool, ILogger<FunctionRouter> logger)
 {
 _compilePromptTool = compilePromptTool;
 _saveThoughtTool = saveThoughtTool;
 _logger = logger;
 }

 public Task<string> ExecuteFunctionAsync(string functionName, string jsonArgs, CancellationToken ct = default)
 {
 try
 {
 var args = JsonDocument.Parse(jsonArgs).RootElement;
 return functionName switch
 {
 "compilePrompt" => _compilePromptTool.ExecuteAsync(args, ct),
 "saveThought" => _saveThoughtTool.ExecuteAsync(args, ct),
 _ => Task.FromResult(JsonSerializer.Serialize(new { error = "unknown function" }))
 };
 }
 catch (System.Exception ex)
 {
 _logger.LogError(ex, "FunctionRouter execution failed");
 return Task.FromResult(JsonSerializer.Serialize(new { error = ex.Message }));
 }
 }
 }
}
