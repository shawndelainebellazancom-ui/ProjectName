// src/ProjectName.Prompting/Entities/Persona.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;

// ========================================================================
// PERSONA - Defines the agent's role, expertise, and voice
// Maps to: @persona { role, expertise, voice }
// ========================================================================
public class Persona : EntityBase
{
    public string Role { get; set; } = String.Empty;
    public string Name { get; set; } = String.Empty;
    public string? Voice { get; set; }
    public string? MetaLevel { get; set; } // Base, Meta, MetaMeta, MetaMetaMeta

    // JSON arrays stored as text
    public string ExpertiseJson { get; set; } = "[]";
    public string StageAffinityJson { get; set; } = "[]";
    public string ConstraintsJson { get; set; } = "[]";

    [NotMapped]
    public List<string> Expertise
    {
        get => JsonSerializer.Deserialize<List<string>>(ExpertiseJson) ?? new();
        set => ExpertiseJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> StageAffinity
    {
        get => JsonSerializer.Deserialize<List<string>>(StageAffinityJson) ?? new();
        set => StageAffinityJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Constraints
    {
        get => JsonSerializer.Deserialize<List<string>>(ConstraintsJson) ?? new();
        set => ConstraintsJson = JsonSerializer.Serialize(value);
    }

    // Navigation properties
    public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    public ICollection<Thought> Thoughts { get; set; } = new List<Thought>();

    // Domain methods
    public bool HasStageAffinity(string stage)
        => StageAffinity.Contains(stage, StringComparer.OrdinalIgnoreCase);

    public bool IsMetaLevel(string level)
        => MetaLevel?.Equals(level, StringComparison.OrdinalIgnoreCase) ?? false;

}
