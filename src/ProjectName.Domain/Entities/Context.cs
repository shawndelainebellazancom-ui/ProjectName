// src/ProjectName.Prompting/Entities/Context.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;

// ========================================================================
// CONTEXT - Provides background, environment, and dependencies
// Maps to: @context { background, environment, constraints }
// ========================================================================
public class Context : EntityBase
{
    public Guid? PersonaId { get; set; }
    public Guid? IntentId { get; set; }

    public string BackgroundJson { get; set; } = "[]";
    public string EnvironmentJson { get; set; } = "[]";
    public string ConstraintsJson { get; set; } = "[]";
    public string DependenciesJson { get; set; } = "[]";

    [NotMapped]
    public List<string> Background
    {
        get => JsonSerializer.Deserialize<List<string>>(BackgroundJson) ?? new();
        set => BackgroundJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Environment
    {
        get => JsonSerializer.Deserialize<List<string>>(EnvironmentJson) ?? new();
        set => EnvironmentJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Constraints
    {
        get => JsonSerializer.Deserialize<List<string>>(ConstraintsJson) ?? new();
        set => ConstraintsJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Dependencies
    {
        get => JsonSerializer.Deserialize<List<string>>(DependenciesJson) ?? new();
        set => DependenciesJson = JsonSerializer.Serialize(value);
    }

    // Navigation properties
    public Persona? Persona { get; set; }
    public Intent? Intent { get; set; }
    public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();

    // Domain methods
    public void AddEnvironmentVariable(string key, string value)
    {
        var env = Environment;
        env.Add($"{key}={value}");
        Environment = env;
    }
}