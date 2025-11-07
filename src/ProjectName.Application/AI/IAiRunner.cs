// ============================================================================
// FILE: src/ProjectName.Application/AI/IAiRunner.cs
// ============================================================================
namespace ProjectName.Application.AI;

/// <summary>
/// Minimal abstraction for AI execution (LLM call).
/// </summary>
public interface IAiRunner
{
    Task<string?> RunAsync(string prompt, CancellationToken ct = default);
}
