using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProjectName.Domain.Entities;

// ========================================================================
// PROMPT - Aggregate Root that ties everything together
// Represents a complete executable prompt contract
// ========================================================================
public class Prompt : EntityBase
{
    // Required relationships
    public Guid PersonaId { get; set; }
    public Persona? Persona { get; set; } 

    public Guid IntentId { get; set; }
    public Intent? Intent { get; set; }

    // Optional relationships
    public Guid? ContextId { get; set; }
    public Context? Context { get; set; }

    public Guid? FormatId { get; set; }
    public Format? Format { get; set; }

    public Guid? ConstraintId { get; set; }
    public Constraint? Constraint { get; set; }

    public Guid? ThoughtId { get; set; }
    public Thought? Thought { get; set; }

    // Prompt lifecycle
    public string? Version { get; set; } // Semantic versioning
    public string? MdcFilePath { get; set; } // Path to .mdc file
    public string? CompiledPrompt { get; set; } // Final compiled prompt text
    public DateTime? LastExecutedAt { get; set; }
    public int ExecutionCount { get; set; } = 0;

    // Navigation
    public ICollection<Cycle> Cycles { get; set; } = new List<Cycle>();

    // Domain methods
    public string CompileToMdc()
    {
        var mdc = $@"@persona:
  role: ""{Persona?.Role}""
  name: ""{Persona?.Name}""
  voice: ""{Persona?.Voice}""
  expertise: {JsonSerializer.Serialize(Persona?.Expertise)}

@intent:
  goal: ""{Intent?.Goal}""
  scope: ""{Intent?.Scope}""
  level: ""{Intent?.Level}""
";

        if (Context != null)
        {
            mdc += $@"
@context:
  background: {JsonSerializer.Serialize(Context.Background)}
  environment: {JsonSerializer.Serialize(Context.Environment)}
  dependencies: {JsonSerializer.Serialize(Context.Dependencies)}
";
        }

        if (Format != null)
        {
            mdc += $@"
@format:
  schema: ""{Format.Schema}""
  sections: {JsonSerializer.Serialize(Format.Sections)}
  rules: {JsonSerializer.Serialize(Format.Rules)}
";
        }

        if (Constraint != null)
        {
            mdc += $@"
@constraints:
  boundaries: {JsonSerializer.Serialize(Constraint.Boundaries)}
  requirements: {JsonSerializer.Serialize(Constraint.Requirements)}
";
        }

        if (Thought != null)
        {
            mdc += $@"
@thought:
  model: ""{Thought.Model}""
  steps: {JsonSerializer.Serialize(Thought.Steps)}
";
        }

        return mdc;
    }

    public void MarkExecuted()
    {
        LastExecutedAt = DateTime.UtcNow;
        ExecutionCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    public Prompt CreateEvolution(string reason)
    {
        return new Prompt
        {
            Persona = this.Persona,
            PersonaId = this.PersonaId,
            Intent = this.Intent,
            IntentId = this.IntentId,
            Context = this.Context,
            ContextId = this.ContextId,
            Format = this.Format,
            FormatId = this.FormatId,
            Constraint = this.Constraint,
            ConstraintId = this.ConstraintId,
            Thought = this.Thought,
            ThoughtId = this.ThoughtId,
            Version = IncrementVersion(this.Version ?? "1.0.0"),
            DisplayName = $"{this.DisplayName} (evolved: {reason})"
        };
    }

    private static string IncrementVersion(string version)
    {
        var parts = version.Split('.');
        if (parts.Length == 3 && int.TryParse(parts[2], out var patch))
        {
            return $"{parts[0]}.{parts[1]}.{patch + 1}";
        }
        return "1.0.0";
    }

}
