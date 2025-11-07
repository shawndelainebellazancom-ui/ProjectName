using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ProjectName.Application.AI;

/// <summary>
/// Example implementation that calls an external AI API.
/// Replace with Ollama, OpenAI, Azure OpenAI, etc.
/// </summary>
public class AiRunner : IAiRunner
{
    private readonly HttpClient _http;

    public AiRunner(HttpClient httpClient)
    {
        _http = httpClient;
    }

    public async Task<string?> RunAsync(string prompt, CancellationToken ct = default)
    {
        var body = new { prompt = prompt };
        var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        // Example: call your AI endpoint
        var resp = await _http.PostAsync("http://localhost:11434/api/generate", content, ct);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync(ct);
        return json;
    }
}
