// ============================================================================
// PMCR-O MCP SERVER
// Model Context Protocol Server for VS Code Integration
// Runs LOCALLY, communicates with OrchestrationApi
// ============================================================================

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

var builder = Host.CreateApplicationBuilder(args);

// ============================================================================
// CONFIGURATION
// ============================================================================

var orchestrationApiUrl = builder.Configuration["ORCHESTRATION_API_URL"] 
    ?? "http://localhost:5100";

builder.Services.AddHttpClient("OrchestrationApi", client =>
{
    client.BaseAddress = new Uri(orchestrationApiUrl);
    client.Timeout = TimeSpan.FromMinutes(5); // Long timeout for agent execution
});

builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Information);
});

// ============================================================================
// MCP SERVER SETUP
// ============================================================================

builder.Services.AddSingleton<McpServerHandler>();
builder.Services.AddHostedService<McpServerService>();

var app = builder.Build();

app.Run();

// ============================================================================
// MCP SERVER HANDLER
// Implements Model Context Protocol specification
// ============================================================================

public class McpServerHandler
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<McpServerHandler> _logger;

    public McpServerHandler(
        IHttpClientFactory httpClientFactory,
        ILogger<McpServerHandler> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<string> HandleRequestAsync(string jsonRequest)
    {
        try
        {
            var request = JsonSerializer.Deserialize<McpRequest>(jsonRequest);
            
            if (request == null)
            {
                return CreateErrorResponse("Invalid JSON request");
            }

            return request.Method switch
            {
                "tools/list" => await ListToolsAsync(),
                "tools/call" => await CallToolAsync(request.Params),
                "initialize" => CreateInitializeResponse(),
                _ => CreateErrorResponse($"Unknown method: {request.Method}")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling MCP request");
            return CreateErrorResponse(ex.Message);
        }
    }

    private async Task<string> ListToolsAsync()
    {
        var tools = new[]
        {
            new McpTool
            {
                Name = "compile_prompt",
                Description = "Compiles a .mdc prompt into executable format",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        promptId = new { type = "string", description = "The GUID of the prompt to compile" }
                    },
                    required = new[] { "promptId" }
                }
            },
            new McpTool
            {
                Name = "execute_cycle",
                Description = "Executes a full PMCR-O cycle (Plan → Make → Check → Reflect → Optimize)",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        intentId = new { type = "string", description = "The GUID of the intent to execute" },
                        startStage = new { type = "string", description = "Starting stage (default: Plan)", @default = "Plan" }
                    },
                    required = new[] { "intentId" }
                }
            },
            new McpTool
            {
                Name = "create_persona",
                Description = "Creates a new agent persona",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        name = new { type = "string", description = "Persona name" },
                        role = new { type = "string", description = "Agent role (e.g., 'Architect', 'Coder')" },
                        expertise = new { type = "array", items = new { type = "string" }, description = "Areas of expertise" }
                    },
                    required = new[] { "name", "role" }
                }
            },
            new McpTool
            {
                Name = "query_thoughts",
                Description = "Queries the thought database for reasoning trails",
                InputSchema = new
                {
                    type = "object",
                    properties = new
                    {
                        personaId = new { type = "string", description = "Filter by persona GUID" },
                        intentId = new { type = "string", description = "Filter by intent GUID" },
                        model = new { type = "string", description = "Thought model (ChainOfThought, TreeOfThought, GraphOfThought)" }
                    }
                }
            }
        };

        var response = new
        {
            tools
        };

        return JsonSerializer.Serialize(response);
    }

    private async Task<string> CallToolAsync(JsonElement? @params)
    {
        if (@params == null)
        {
            return CreateErrorResponse("Missing params");
        }

        var toolName = @params.Value.GetProperty("name").GetString();
        var arguments = @params.Value.GetProperty("arguments");

        var client = _httpClientFactory.CreateClient("OrchestrationApi");

        return toolName switch
        {
            "compile_prompt" => await CompilePromptAsync(client, arguments),
            "execute_cycle" => await ExecuteCycleAsync(client, arguments),
            "create_persona" => await CreatePersonaAsync(client, arguments),
            "query_thoughts" => await QueryThoughtsAsync(client, arguments),
            _ => CreateErrorResponse($"Unknown tool: {toolName}")
        };
    }

    private async Task<string> CompilePromptAsync(HttpClient client, JsonElement arguments)
    {
        var promptId = arguments.GetProperty("promptId").GetString();
        var response = await client.PostAsync($"/api/prompts/{promptId}/compile", null);
        var content = await response.Content.ReadAsStringAsync();
        
        return CreateToolResponse(content);
    }

    private async Task<string> ExecuteCycleAsync(HttpClient client, JsonElement arguments)
    {
        var intentId = arguments.GetProperty("intentId").GetString();
        var startStage = arguments.TryGetProperty("startStage", out var stage) 
            ? stage.GetString() 
            : "Plan";

        var payload = JsonSerializer.Serialize(new { intentId, startStage });
        var httpContent = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
        
        var response = await client.PostAsync("/api/orchestrator/execute", httpContent);
        var content = await response.Content.ReadAsStringAsync();
        
        return CreateToolResponse(content);
    }

    private async Task<string> CreatePersonaAsync(HttpClient client, JsonElement arguments)
    {
        var payload = JsonSerializer.Serialize(arguments);
        var httpContent = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
        
        var response = await client.PostAsync("/api/personas", httpContent);
        var content = await response.Content.ReadAsStringAsync();
        
        return CreateToolResponse(content);
    }

    private async Task<string> QueryThoughtsAsync(HttpClient client, JsonElement arguments)
    {
        var queryParams = new List<string>();
        
        if (arguments.TryGetProperty("personaId", out var personaId))
            queryParams.Add($"personaId={personaId.GetString()}");
        
        if (arguments.TryGetProperty("intentId", out var intentId))
            queryParams.Add($"intentId={intentId.GetString()}");
        
        if (arguments.TryGetProperty("model", out var model))
            queryParams.Add($"model={model.GetString()}");

        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var response = await client.GetAsync($"/api/thoughts{queryString}");
        var content = await response.Content.ReadAsStringAsync();
        
        return CreateToolResponse(content);
    }

    private string CreateInitializeResponse()
    {
        var response = new
        {
            protocolVersion = "2024-11-05",
            serverInfo = new
            {
                name = "pmcro-mcp-server",
                version = "1.0.0"
            },
            capabilities = new
            {
                tools = new { }
            }
        };

        return JsonSerializer.Serialize(response);
    }

    private string CreateToolResponse(string content)
    {
        var response = new
        {
            content = new[]
            {
                new
                {
                    type = "text",
                    text = content
                }
            }
        };

        return JsonSerializer.Serialize(response);
    }

    private string CreateErrorResponse(string error)
    {
        var response = new
        {
            error = new
            {
                code = -32000,
                message = error
            }
        };

        return JsonSerializer.Serialize(response);
    }
}

// ============================================================================
// MCP SERVER SERVICE (Hosted Service)
// ============================================================================

public class McpServerService : BackgroundService
{
    private readonly McpServerHandler _handler;
    private readonly ILogger<McpServerService> _logger;

    public McpServerService(
        McpServerHandler handler,
        ILogger<McpServerService> logger)
    {
        _handler = handler;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MCP Server started. Reading from stdin...");

        using var reader = new StreamReader(Console.OpenStandardInput());
        using var writer = new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var line = await reader.ReadLineAsync(stoppingToken);
                
                if (string.IsNullOrEmpty(line))
                    continue;

                _logger.LogDebug("Received request: {Request}", line);

                var response = await _handler.HandleRequestAsync(line);
                
                await writer.WriteLineAsync(response);
                _logger.LogDebug("Sent response: {Response}", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing MCP request");
            }
        }
    }
}

// ============================================================================
// DATA CONTRACTS
// ============================================================================

public record McpRequest
{
    public string? Method { get; init; }
    public JsonElement? Params { get; init; }
}

public record McpTool
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required object InputSchema { get; init; }
}
