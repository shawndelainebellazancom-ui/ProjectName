// src/ProjectName.Prompting/Entities/Intent.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;
// ========================================================================
// INTENT - Captures the goal, scope, and deliverable
// Maps to: @intent { goal, scope, level }
// ========================================================================
public class Intent : EntityBase
{
    public required string Goal { get; set; }
    public string? Description { get; set; }
    public required string Scope { get; set; }
    public required string Level { get; set; } // Base, Meta, MetaMeta, MetaMetaMeta
    public Guid? ParentIntentId { get; set; }

    public string TagsJson { get; set; } = "[]";

    [NotMapped]
    public List<string> Tags
    {
        get => JsonSerializer.Deserialize<List<string>>(TagsJson) ?? new();
        set => TagsJson = JsonSerializer.Serialize(value);
    }

    // Navigation properties
    public Intent? ParentIntent { get; set; }
    public ICollection<Intent> ChildIntents { get; set; } = new List<Intent>();
    public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();
    public ICollection<Cycle> Cycles { get; set; } = new List<Cycle>();

    // Domain methods
    public bool IsRootIntent() => ParentIntentId == null;
    public bool HasTag(string tag) => Tags.Contains(tag, StringComparer.OrdinalIgnoreCase);

    public void AddChildIntent(Intent child)
    {
        child.ParentIntentId = this.Id;
        ChildIntents.Add(child);
    }
}