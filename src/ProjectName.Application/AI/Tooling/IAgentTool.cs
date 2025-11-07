using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectName.Application.AI.Tooling
{
 public interface IAgentTool
 {
 /// <summary>
 /// Executes the tool with the provided JSON arguments and returns a JSON-serializable result string.
 /// </summary>
 Task<string> ExecuteAsync(JsonElement args, CancellationToken ct = default);
 }
}
