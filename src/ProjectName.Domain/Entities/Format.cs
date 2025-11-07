// src/ProjectName.Prompting/Entities/Format.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;
// ========================================================================
// FORMAT - Defines output structure, sections, and style
// Maps to: @format { schema, rules, observability }
// ========================================================================
public class Format : EntityBase
{
    public required string Schema { get; set; } // "markdown", "json", "yaml", "code"
    public string? OutputType { get; set; } // "narrative", "bullet-list", "structured"
    public Guid? IntentId { get; set; }

    public string RulesJson { get; set; } = "[]";
    public string SectionsJson { get; set; } = "[]";
    public string ObservabilityJson { get; set; } = "[]";

    [NotMapped]
    public List<string> Rules
    {
        get => JsonSerializer.Deserialize<List<string>>(RulesJson) ?? new();
        set => RulesJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Sections
    {
        get => JsonSerializer.Deserialize<List<string>>(SectionsJson) ?? new();
        set => SectionsJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Observability
    {
        get => JsonSerializer.Deserialize<List<string>>(ObservabilityJson) ?? new();
        set => ObservabilityJson = JsonSerializer.Serialize(value);
    }

    // Navigation properties
    public Intent? Intent { get; set; }
    public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();

    // Domain methods
    public bool IsStructured() => Schema == "json" || Schema == "yaml";
    public void AddSection(string section) => Sections = new List<string>(Sections) { section };
}