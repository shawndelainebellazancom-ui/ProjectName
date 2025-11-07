// src/ProjectName.Application/Services/PromptCompiler.cs
using ProjectName.Domain.Entities;
using ProjectName.Domain.ValueObjects;
using System.Text;
using System.Text.Json;

namespace ProjectName.Application.Services;

/// <summary>
/// Compiles domain entities (Persona, Intent, Context, Format, Constraint)
/// into executable .mdc (Meta-Description Compilation) format prompts.
/// This is YOUR domain logic - the heart of domain-awareness.
/// </summary>
public class PromptCompiler
{
    /// <summary>
    /// Compiles a complete prompt from domain entities into .mdc format
    /// </summary>
    public string Compile(
        Persona? persona,
        Intent? intent,
        Context? context = null,
        Format? format = null,
        Constraint? constraint = null)
    {
        var sb = new StringBuilder();

        // @persona section
        if (persona != null)
        {
            sb.AppendLine("@persona {");
            sb.AppendLine($"  role: \"{persona.Role}\"");
            sb.AppendLine($"  name: \"{persona.Name}\"");
            sb.AppendLine($"  voice: \"{persona.Voice}\"");
            sb.AppendLine($"  meta_level: \"{persona.MetaLevel}\"");

            if (!string.IsNullOrEmpty(persona.ExpertiseJson))
            {
                var expertise = JsonSerializer.Deserialize<string[]>(persona.ExpertiseJson);
                if (expertise?.Length > 0)
                {
                    sb.AppendLine("  expertise: [");
                    foreach (var e in expertise)
                    {
                        sb.AppendLine($"    \"{e}\"");
                    }
                    sb.AppendLine("  ]");
                }
            }

            if (!string.IsNullOrEmpty(persona.StageAffinityJson))
            {
                var stages = JsonSerializer.Deserialize<string[]>(persona.StageAffinityJson);
                if (stages?.Length > 0)
                {
                    sb.AppendLine("  stage_affinity: [");
                    foreach (var stage in stages)
                    {
                        sb.AppendLine($"    \"{stage}\"");
                    }
                    sb.AppendLine("  ]");
                }
            }

            sb.AppendLine("}");
            sb.AppendLine();
        }

        // @intent section
        if (intent != null)
        {
            sb.AppendLine("@intent {");
            sb.AppendLine($"  goal: \"{EscapeString(intent.Goal)}\"");
            if (!string.IsNullOrEmpty(intent.Scope))
                sb.AppendLine($"  scope: \"{EscapeString(intent.Scope)}\"");
            if (!string.IsNullOrEmpty(intent.Description))
                sb.AppendLine($"  deliverable: \"{EscapeString(intent.Description)}\"");
            sb.AppendLine("}");
            sb.AppendLine();
        }

        // @context section
        if (context != null)
        {
            sb.AppendLine("@context {");

            if (context.Background != null && context.Background.Count > 0)
            {
                sb.AppendLine("  background: [");
                foreach (var item in context.Background)
                {
                    sb.AppendLine($"    \"{EscapeString(item)}\"");
                }
                sb.AppendLine("  ]");
            }

            if (context.Environment != null && context.Environment.Count > 0)
            {
                sb.AppendLine("  environment: [");
                foreach (var item in context.Environment)
                {
                    sb.AppendLine($"    \"{EscapeString(item)}\"");
                }
                sb.AppendLine("  ]");
            }

            if (context.Dependencies != null && context.Dependencies.Count > 0)
            {
                sb.AppendLine("  dependencies: [");
                foreach (var item in context.Dependencies)
                {
                    sb.AppendLine($"    \"{EscapeString(item)}\"");
                }
                sb.AppendLine("  ]");
            }

            if (context.Constraints != null && context.Constraints.Count > 0)
            {
                sb.AppendLine("  constraints: [");
                foreach (var item in context.Constraints)
                {
                    sb.AppendLine($"    \"{EscapeString(item)}\"");
                }
                sb.AppendLine("  ]");
            }

            sb.AppendLine("}");
            sb.AppendLine();
        }

        // @format section
        if (format != null)
        {
            sb.AppendLine("@format {");

            if (!string.IsNullOrEmpty(format.SectionsJson))
            {
                var sections = JsonSerializer.Deserialize<string[]>(format.SectionsJson);
                if (sections?.Length > 0)
                {
                    sb.AppendLine("  sections: [");
                    foreach (var section in sections)
                    {
                        sb.AppendLine($"    \"{section}\"");
                    }
                    sb.AppendLine("  ]");
                }
            }

            if (!string.IsNullOrEmpty(format.OutputType))
                sb.AppendLine($"  output_type: \"{EscapeString(format.OutputType)}\"");

            if (!string.IsNullOrEmpty(format.RulesJson))
            {
                var rules = JsonSerializer.Deserialize<string[]>(format.RulesJson);
                if (rules?.Length > 0)
                {
                    sb.AppendLine("  rules: [");
                    foreach (var rule in rules)
                    {
                        sb.AppendLine($"    \"{rule}\"");
                    }
                    sb.AppendLine("  ]");
                }
            }

            sb.AppendLine("}");
            sb.AppendLine();
        }

        // @constraints section
        if (constraint != null)
        {
            sb.AppendLine("@constraints {");

            if (!string.IsNullOrEmpty(constraint.BoundariesJson))
            {
                var boundaries = JsonSerializer.Deserialize<string[]>(constraint.BoundariesJson);
                if (boundaries?.Length > 0)
                {
                    sb.AppendLine("  boundaries: [");
                    foreach (var boundary in boundaries)
                    {
                        sb.AppendLine($"    \"{boundary}\"");
                    }
                    sb.AppendLine("  ]");
                }
            }

            if (!string.IsNullOrEmpty(constraint.RequirementsJson))
            {
                var requirements = JsonSerializer.Deserialize<string[]>(constraint.RequirementsJson);
                if (requirements?.Length > 0)
                {
                    sb.AppendLine("  requirements: [");
                    foreach (var req in requirements)
                    {
                        sb.AppendLine($"    \"{req}\"");
                    }
                    sb.AppendLine("  ]");
                }
            }

            sb.AppendLine("}");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    /// <summary>
    /// Compiles a Prompt entity (which already contains all sections) to .mdc format
    /// </summary>
    public string CompileToMdc(Prompt prompt)
    {
        // If a prompt already has a compiled prompt, return it
        if (!string.IsNullOrEmpty(prompt.CompiledPrompt))
        {
            return prompt.CompiledPrompt;
        }

        // Fallback to the Prompt's own CompileToMdc method
        return prompt.CompileToMdc();
    }

    /// <summary>
    /// Creates a system message for SK/MAF agents based on PMCR-O role
    /// </summary>
    public string CreateSystemMessage(string role, MetaLevel metaLevel)
    {
        var baseMessage = role.ToLower() switch
        {
            "planner" => """
                You are the Planner in the PMCR-O framework.
                You extract minimal structure and create actionable plans.
                You use Tree of Thought to evaluate multiple solution paths.
                You design with modularity and adaptability in mind.
                You self-reflect on your planning process and predict optimization opportunities.
                """,

            "maker" => """
                You are the Maker in the PMCR-O framework.
                You generate concrete artifacts from plans.
                You create specifications, code, components, and scaffolds.
                You focus on working implementations, not placeholders.
                You output structured results that subsequent stages can consume.
                """,

            "checker" => """
                You are the Checker in the PMCR-O framework.
                You validate against plans and requirements.
                You compile, test, and align with intended outcomes.
                When you fail, you hand detailed feedback to the Reflector.
                You focus on quality, security, performance, and maintainability.
                """,

            "reflector" => """
                You are the Reflector in the PMCR-O framework.
                You analyze errors and the entire process.
                You produce corrective blueprints and insights.
                You turn failure into generative intent.
                You identify patterns, inefficiencies, and improvement opportunities.
                You generate meta-cognitive insights about the development process.
                """,

            "optimizer" => """
                You are the Optimizer in the PMCR-O framework.
                You refine structure for maintainability, performance, and elegance.
                You apply optimization patterns and architectural improvements.
                You consider both technical and process optimizations.
                You checkpoint state and prepare for next cycles.
                You focus on continuous improvement and evolution.
                """,

            "orchestrator" => """
                You are the Orchestrator in the PMCR-O framework.
                You receive intent as a seed, not a specification.
                You reflect on what the intent means to you.
                You notice gaps, risks, and ambiguities with curiosity.
                You refine intent before passing it forward.
                You maintain workflow state and decide on cycles, pivots, or completion.
                You generate new intents from your own optimized outputs.
                """,

            _ => $"You are a {role} agent in the PMCR-O framework."
        };

        // Add meta-level awareness
        var metaSuffix = metaLevel switch
        {
            MetaLevel.Base => "\n\nYou operate at the Base level, executing concrete workflows.",
            MetaLevel.Meta => "\n\nYou operate at the Meta level, analyzing patterns and generating architecture.",
            MetaLevel.MetaMeta => "\n\nYou operate at the Meta-Meta level, generating prompts that shape the system itself.",
            _ => ""
        };

        return baseMessage + metaSuffix;
    }

    private string FormatJson(string json)
    {
        try
        {
            var obj = JsonSerializer.Deserialize<object>(json);
            return JsonSerializer.Serialize(obj, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }
        catch
        {
            return json;
        }
    }

    private string EscapeString(string input)
    {
        return input.Replace("\"", "\\\"").Replace("\n", "\\n");
    }
}