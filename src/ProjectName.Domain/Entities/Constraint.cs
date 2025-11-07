// src/ProjectName.Prompting/Entities/Constraints.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace ProjectName.Domain.Entities;

// ========================================================================
// CONSTRAINT - Encodes boundaries, requirements, and non-negotiables
// Maps to: @constraints { boundaries, requirements }
// ========================================================================
public class Constraint : EntityBase
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public string? ConstraintType { get; set; } // "security", "performance", "business"
    public Guid? PersonaId { get; set; }
    public Guid? IntentId { get; set; }

    public string BoundariesJson { get; set; } = "[]";
    public string RequirementsJson { get; set; } = "[]";

    [NotMapped]
    public List<string> Boundaries
    {
        get => JsonSerializer.Deserialize<List<string>>(BoundariesJson) ?? new();
        set => BoundariesJson = JsonSerializer.Serialize(value);
    }

    [NotMapped]
    public List<string> Requirements
    {
        get => JsonSerializer.Deserialize<List<string>>(RequirementsJson) ?? new();
        set => RequirementsJson = JsonSerializer.Serialize(value);
    }

    // Navigation properties
    public Persona? Persona { get; set; }
    public Intent? Intent { get; set; }
    public ICollection<Prompt> Prompts { get; set; } = new List<Prompt>();

    // Domain methods
    public bool IsViolatedBy(string action)
        => Boundaries.Any(b => action.Contains(b, StringComparison.OrdinalIgnoreCase));
}