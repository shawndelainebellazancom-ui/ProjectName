// src/ProjectName.Prompting/Entities/Cycle.cs
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;

// ========================================================================
// CYCLE - Represents a PMCR-O loop
// Links prompts to their lifecycle stages
// ========================================================================
public class Cycle : EntityBase
{
    public required string Stage { get; set; } // Plan, Make, Check, Reflect, Optimize, Orchestrate
    public required string Status { get; set; } // Started, InProgress, Completed, Failed, Locked
    public Guid IntentId { get; set; }
    public Guid? PromptId { get; set; }
    public Guid? ParentCycleId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public TimeSpan? Duration { get; set; }

    public string? InputJson { get; set; }
    public string? OutputJson { get; set; }
    public string? ErrorJson { get; set; }

    [NotMapped]
    public Dictionary<string, object>? Input
    {
        get => string.IsNullOrEmpty(InputJson) ? null : JsonSerializer.Deserialize<Dictionary<string, object>>(InputJson);
        set => InputJson = value != null ? JsonSerializer.Serialize(value) : null;
    }

    [NotMapped]
    public Dictionary<string, object>? Output
    {
        get => string.IsNullOrEmpty(OutputJson) ? null : JsonSerializer.Deserialize<Dictionary<string, object>>(OutputJson);
        set => OutputJson = value != null ? JsonSerializer.Serialize(value) : null;
    }

    [NotMapped]
    public Dictionary<string, object>? Error
    {
        get => string.IsNullOrEmpty(ErrorJson) ? null : JsonSerializer.Deserialize<Dictionary<string, object>>(ErrorJson);
        set => ErrorJson = value != null ? JsonSerializer.Serialize(value) : null;
    }

    // Navigation properties
    public Intent Intent { get; set; } = null!;
    public Prompt? Prompt { get; set; }
    public Cycle? ParentCycle { get; set; }
    public ICollection<Cycle> ChildCycles { get; set; } = new List<Cycle>();

    // Domain methods
    public void Complete(Dictionary<string, object> output)
    {
        Status = "Completed";
        CompletedAt = DateTime.UtcNow;
        Duration = CompletedAt - Timestamp;
        Output = output;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Fail(string reason, Exception? exception = null)
    {
        Status = "Failed";
        CompletedAt = DateTime.UtcNow;
        Duration = CompletedAt - Timestamp;
        Error = new Dictionary<string, object>
        {
            ["reason"] = reason,
            ["exception"] = exception?.ToString() ?? "N/A",
            ["timestamp"] = DateTime.UtcNow
        };
        UpdatedAt = DateTime.UtcNow;
    }

    public void Lock(string reason)
    {
        Status = "Locked";
        Error = new Dictionary<string, object>
        {
            ["reason"] = reason,
            ["timestamp"] = DateTime.UtcNow
        };
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsTerminal() => Status is "Completed" or "Failed" or "Locked";

    public Cycle CreateChildCycle(string stage)
    {
        return new Cycle
        {
            Stage = stage,
            Status = "Started",
            IntentId = this.IntentId,
            PromptId = this.PromptId,
            ParentCycleId = this.Id
        };
    }
}