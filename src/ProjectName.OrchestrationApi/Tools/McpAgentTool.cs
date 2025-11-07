using System.Text.Json;
using ModelContextProtocol.Server;
using ModelContextProtocol.Server.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;

namespace ProjectName.OrchestrationApi.Tools
{
    public static class McpAgentTool
    {
        // Call app.MapMcpAgentTool() in Program.cs after building the app
        public static void MapMcpAgentTool(this Microsoft.AspNetCore.Builder.WebApplication app)
        {
            var server = app.Services.GetRequiredService<IMcpServer>();

            server.RegisterTool(new McpTool
            {
                Name = "agent.run_code_assistant",
                Description = "Run the local agent code assistant (proxy to local model/agent).",
                Inputs = new JsonSchema
                {
                    Type = "object",
                    Properties =
                    {
                        ["filePath"] = new JsonSchema { Type = "string", Description = "File path of code context (optional)." },
                        ["prompt"] = new JsonSchema { Type = "string", Description = "User prompt / task." }
                    },
                    Required = new System.Collections.Generic.List<string> { "prompt" }
                },
                Outputs = new JsonSchema { Type = "object" }
            }, async (context, input, cancellationToken) =>
            {
                // input is a JsonElement
                string prompt = input.TryGetProperty("prompt", out var p) ? p.GetString() ?? string.Empty : string.Empty;
                var config = app.Configuration;
                var useLocal = bool.TryParse(config["LocalModel:UseLocal"], out var b) ? b : true;
                if (!useLocal)
                {
                    return JsonSerializer.SerializeToElement(new { ok = false, message = "Cloud path not implemented." });
                }

                var modelEndpoint = config["LocalModel:Endpoint"] ?? "http://127.0.0.1:11434/api/generate";
                var model = config["LocalModel:Model"] ?? "llama3.2";

                using var http = new HttpClient();
                var body = new { model = model, prompt = prompt, stream = false };
                var res = await http.PostAsJsonAsync(modelEndpoint, body, cancellationToken);
                var json = await res.Content.ReadAsStringAsync(cancellationToken);
                try
                {
                    var parsed = JsonSerializer.Deserialize<JsonElement>(json);
                    return parsed;
                }
                catch
                {
                    return JsonSerializer.SerializeToElement(new { ok = false, raw = json });
                }
            });
        }
    }
}
