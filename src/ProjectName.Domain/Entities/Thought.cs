using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;

// ========================================================================
// THOUGHT - Models reasoning steps and cognitive trail
// Maps to: @thought { model, steps, outcome }
// ========================================================================
public class Thought : EntityBase
{
    public required string Model { get; set; } // ChainOfThought, TreeOfThought, GraphOfThought
    public string? Outcome { get; set; }
    public Guid? PersonaId { get; set; }
    public Guid? IntentId { get; set; }

    public string StepsJson { get; set; } = "[]";
    public string BranchesJson { get; set; } = "[]"; // For Tree/Graph models

    [NotMapped]
    public List<string> Steps
    {
        get => JsonSerializer.Deserialize<List<string>>(StepsJson) ?? new();
        set => StepsJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<ThoughtBranch> Branches
    {
        get => JsonSerializer.Deserialize<List<ThoughtBranch>>(BranchesJson) ?? new();
        set => BranchesJson = JsonSerializer.Serialize(value);
    }

    // Navigation properties
    public Persona? Persona { get; set; }
    public Intent? Intent { get; set; }
    public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();

    // Domain methods
    public bool IsLinear() => Model == "ChainOfThought";
    public bool IsBranching() => Model == "TreeOfThought" || Model == "GraphOfThought";
    public void AddStep(string step) => Steps = new List<string>(Steps) { step };
}

// Supporting class for Thought branches
public class ThoughtBranch
{
    public string BranchId { get; set; } = Guid.NewGuid().ToString();
    public List<string> Steps { get; set; } = new();
    public string? Outcome { get; set; }
    public double Confidence { get; set; }
}
