namespace ProjectName.Domain.ValueObjects
{
    /// <summary>
    /// Result returned by any agent execution.
    /// Pure domain type, no dependency on Application DTOs.
    /// </summary>
    public record AgentResult(
        bool Success,
        string Message,
        object? Data = null
    );
}
