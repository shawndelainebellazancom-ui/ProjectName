using Microsoft.Extensions.Logging;
using ProjectName.Application.AI;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectName.Application.AI
{
 // Minimal agent message model used by application-level agents
 public record AgentMessage(string Content);

 // Application-level agent abstraction
 public interface IAgent
 {
 IAsyncEnumerable<AgentMessage> InvokeAsync(string input, CancellationToken ct = default);
 }

 // Factory that produces lightweight agents backed by IAiRunner
 public class AgentFactory
 {
 private readonly IAiRunner _aiRunner;
 private readonly ILogger<AgentFactory> _logger;

 public AgentFactory(IAiRunner aiRunner, ILogger<AgentFactory> logger)
 {
 _aiRunner = aiRunner;
 _logger = logger;
 }

 public Task<IAgent> CreatePlannerAgentAsync()
 {
 return Task.FromResult<IAgent>(new ChatRunner(_aiRunner, _logger));
 }

 public Task<IAgent> CreateMakerAgentAsync()
 {
 return Task.FromResult<IAgent>(new ChatRunner(_aiRunner, _logger));
 }

 // Basic chat-runner that delegates to IAiRunner and yields a single message
 private class ChatRunner : IAgent
 {
 private readonly IAiRunner _ai;
 private readonly ILogger _logger;

 public ChatRunner(IAiRunner ai, ILogger logger)
 {
 _ai = ai;
 _logger = logger;
 }

 public async IAsyncEnumerable<AgentMessage> InvokeAsync(string input, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
 {
 string? result = null;
 try
 {
 result = await _ai.RunAsync(input, ct);
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "Agent invocation failed");
 }

 if (!string.IsNullOrEmpty(result))
 {
 yield return new AgentMessage(result);
 }
 }
 }
 }
}
