using Microsoft.Extensions.Logging;
using Microsoft.Extensions.AI;

namespace ProjectName.Application.AI
{
    public class OllamaAiRunner : IAiRunner
    {
        private readonly IChatClient _chatClient;
        private readonly ILogger<OllamaAiRunner> _logger;

        public OllamaAiRunner(IChatClient chatClient, ILogger<OllamaAiRunner> logger)
        {
            _chatClient = chatClient;
            _logger = logger;
        }

        public async Task<string?> RunAsync(string prompt, CancellationToken ct = default)
        {
            try
            {
                // Build a message list
                var messages = new List<ChatMessage>
                {
                    new ChatMessage(ChatRole.User, prompt)
                };

                // Call GetResponseAsync with messages + cancellation token
                var response = await _chatClient.GetResponseAsync(messages, options: null, ct);

                return response?.Text;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OllamaAiRunner failed to run prompt");
                return null;
            }
        }
    }
}
