using System.Collections.Generic;

namespace ProjectName.Domain.ValueObjects
{
    /// <summary>
    /// Result of running a full PMCR-O cycle.
    /// </summary>
    public record CycleResult(
        bool Success,
        string Summary,
        IReadOnlyList<AgentResult> StageResults
    );
}
