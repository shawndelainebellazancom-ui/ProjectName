using System.Threading;
using System.Threading.Tasks;
using ProjectName.Domain.Entities;
using ProjectName.Domain.ValueObjects;  // CycleResult

namespace ProjectName.Domain.Interfaces
{
    /// <summary>
    /// Contract for orchestrating the PMCR-O cycle (Plan → Make → Check → Reflect → Optimize → Orchestrate).
    /// </summary>
    public interface IProcessPipeline
    {
        /// <summary>
        /// Runs a full cycle against the given PromptState.
        /// </summary>
        Task<CycleResult> RunCycleAsync(Prompt prompt, CancellationToken ct = default);
    }
}
