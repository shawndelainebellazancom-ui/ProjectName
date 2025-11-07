using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace ProjectName.Application.AI
{
 public class AppAIAgentAdapter : IAgent
 {
 private readonly AgentFactory _factory;
 private readonly string _name;
 private readonly ILogger<AppAIAgentAdapter>? _logger;

 public AppAIAgentAdapter(AgentFactory factory, string name, ILogger<AppAIAgentAdapter>? logger = null)
 {
 _factory = factory;
 _name = name;
 _logger = logger;
 }

 public async IAsyncEnumerable<AgentMessage> InvokeAsync(string input, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
 {
 string userMessage = input ?? string.Empty;
 string result = string.Empty;
 try
 {
 var agent = await _factory.CreatePlannerAgentAsync();
 var sb = new StringBuilder();
 await foreach (var msg in agent.InvokeAsync(userMessage, ct))
 {
 sb.Append(msg.Content);
 }
 result = sb.ToString();
 }
 catch (System.Exception ex)
 {
 _logger?.LogError(ex, "AppAIAgentAdapter failed to invoke agent");
 result = string.Empty;
 }

 yield return new AgentMessage(result);
 }
 }
}
