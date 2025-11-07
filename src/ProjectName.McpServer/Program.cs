using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

var builder = Host.CreateApplicationBuilder(args);

// ============================================================================
// CONFIGURATION
// ============================================================================

var ollamaUrl = builder.Configuration["OLLAMA_URL"] ?? "http://localhost:11434";

builder.Services.AddSingleton(new OllamaApiClient(ollamaUrl));
builder.Services.AddSingleton<ILLMProvider, OllamaProvider>();

builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Information);
});

// Register minimal CycleEngine and tools
builder.Services.AddSingleton<ICycleEngine, InMemoryCycleEngine>();
builder.Services.AddSingleton<ITool, ExecuteWorkflowTool>();
builder.Services.AddSingleton<ITool, QueryTrailTool>();
builder.Services.AddSingleton<ITool, GeneratePromptTool>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
 app.UseSwagger();
 app.UseSwaggerUI();
}

app.UseCors("VsCodePolicy");

// MCP endpoint
app.MapPost("/mcp/execute", async (HttpContext context) =>
{
    using var reader = new StreamReader(context.Request.Body);
    var requestBody = await reader.ReadToEndAsync();
    var request = JsonSerializer.Deserialize<McpRequest>(requestBody);

    var tool = app.Services.GetServices<ITool>()
                  .FirstOrDefault(t => t.Name == request?.Tool);

    if (tool == null)
        return Results.NotFound($"Tool {request?.Tool} not found");

    var result = tool.Execute(request?.Parameters);
    return Results.Ok(new { result = result });
});

app.MapControllers();
await app.RunAsync();

// Minimal interfaces and implementations (move to separate files if needed)
public interface ITool
{
 string Name { get; }
 object Execute(object? payload);
}

public interface ICycleEngine
{
 string StartCycle(string intentId);
 object? QueryTrail(string cycleId);
 string GeneratePrompt(string template, object context);
}

public class InMemoryCycleEngine : ICycleEngine
{
 private readonly Dictionary<string, object> _store = new();
 public string StartCycle(string intentId)
 {
 var id = Guid.NewGuid().ToString();
 _store[id] = new { IntentId = intentId, Started = DateTime.UtcNow };
 return id;
 }
 public object? QueryTrail(string cycleId)
 {
 _store.TryGetValue(cycleId, out var v);
 return v;
 }
 public string GeneratePrompt(string template, object context)
 {
 // naive interpolation
 return template.Replace("{intentId}", context?.ToString() ?? "");
 }
}

public class ExecuteWorkflowTool : ITool
{
 public string Name => "ExecuteWorkflow";
 private readonly ICycleEngine _engine;
 public ExecuteWorkflowTool(ICycleEngine engine) => _engine = engine;
 public object Execute(object? payload)
 {
 var intentId = payload?.ToString() ?? string.Empty;
 return _engine.StartCycle(intentId);
 }
}

public class QueryTrailTool : ITool
{
 public string Name => "QueryTrail";
 private readonly ICycleEngine _engine;
 public QueryTrailTool(ICycleEngine engine) => _engine = engine;
 public object Execute(object? payload)
 {
 var id = payload?.ToString() ?? string.Empty;
 return _engine.QueryTrail(id) ?? new { NotFound = true };
 }
}

public class GeneratePromptTool : ITool
{
 public string Name => "GeneratePrompt";
 private readonly ICycleEngine _engine;
 public GeneratePromptTool(ICycleEngine engine) => _engine = engine;
 public object Execute(object? payload)
 {
 if (payload is null) return string.Empty;
 var tpl = (payload as dynamic).template as string ?? string.Empty;
 var ctx = (payload as dynamic).context;
 return _engine.GeneratePrompt(tpl, ctx);
 }
}