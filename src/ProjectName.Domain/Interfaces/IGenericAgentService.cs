using System.Threading;
using System.Threading.Tasks;
using ProjectName.Domain.Entities;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.Domain.Interfaces
{
    public interface IGenericAgentService
    {
        Task<AgentResult> ExecuteAsync(Prompt prompt, CancellationToken ct = default);
        string[] GetCapabilities();
    }
}
