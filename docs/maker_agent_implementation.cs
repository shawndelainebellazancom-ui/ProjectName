// ============================================================================
// MAKER AGENT - Uses Semantic Kernel Agent Framework
// Executes plans and generates artifacts (code, configs, documentation)
// ============================================================================

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.ValueObjects;
using System.Text.Json;

namespace ProjectName.Application.Agents;

public class MakerAgent : AgentBase
{
    private readonly ChatCompletionAgent _skAgent;
    private readonly Kernel _kernel;

    public MakerAgent(
        IUnitOfWork unitOfWork,
        ILogger<MakerAgent> logger,
        IConfiguration configuration) 
        : base(unitOfWork, logger)
    {
        // ================================================================
        // SEMANTIC KERNEL SETUP
        // ================================================================
        
        var ollamaEndpoint = configuration["OLLAMA_ENDPOINT"] 
            ?? "http://localhost:11434";
        
        var builder = Kernel.CreateBuilder();
        
        builder.AddOllamaChatCompletion(
            modelId: "codellama:latest", // Specialized for code generation
            endpoint: new Uri(ollamaEndpoint)
        );
        
        _kernel = builder.Build();

        // ================================================================
        // SK AGENT CONFIGURATION
        // ================================================================
        
        _skAgent = new ChatCompletionAgent
        {
            Name = "MakerAgent",
            Instructions = """
                You are the MAKER in a PMCR-O cognitive architecture.
                
                Your role is to execute plans and generate production-grade artifacts.
                
                You MUST:
                1. Read the plan from the Planner stage
                2. Generate complete, functional code (no placeholders)
                3. Follow SOLID principles and enterprise patterns
                4. Include proper error handling and logging
                5. Generate supporting artifacts (Dockerfiles, configs, tests)
                
                CRITICAL RULES:
                - NEVER use localStorage or sessionStorage in browser code
                - All secrets MUST be externalized (Key Vault, env vars)
                - All services MUST be instrumented with OpenTelemetry
                - All code MUST compile without errors
                
                Output format: JSON
                {
                  "artifacts": [
                    {
                      "type": "code|config|dockerfile|test",
                      "path": "relative/path/to/file",
                      "content": "...",
                      "language": "csharp|yaml|dockerfile|..."
                    }
                  ],
                  "summary": "Brief description of what was created"
                }
                """,
            Kernel = _kernel
        };
    }

    public override async Task<AgentResult> ExecuteAsync(
        Intent intent, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("MAKER: Starting execution for Intent {IntentId}", intent.Id);

            // ================================================================
            // RETRIEVE PLAN FROM PREVIOUS STAGE
            // ================================================================
            
            var planCycle = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intent.Id && c.Stage == "Plan" && c.Status == "Completed")
                .OrderByDescending(c => c.Timestamp)
                .FirstOrDefaultAsync(cancellationToken);

            if (planCycle == null)
            {
                return new AgentResult
                {
                    Success = false,
                    Stage = "Make",
                    IntentId = intent.Id,
                    Error = "No completed Plan found for this Intent"
                };
            }

            var plan = planCycle.Output?["plan"]?.ToString() ?? "{}";

            // ================================================================
            // BUILD CONTEXT
            // ================================================================
            
            var context = await BuildContextAsync(intent);
            var constraints = await GetConstraintsAsync(intent);

            // ================================================================
            // INVOKE SK AGENT
            // ================================================================
            
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage(_skAgent.Instructions);
            chatHistory.AddUserMessage($"""
                INTENT:
                - Goal: {intent.Goal}
                - Scope: {intent.Scope}
                - Level: {intent.Level}
                
                PLAN:
                {plan}
                
                CONTEXT:
                {context}
                
                CONSTRAINTS:
                {constraints}
                
                Execute the plan and generate all required artifacts.
                Ensure all code is production-ready and follows enterprise standards.
                """);

            var response = await _skAgent.InvokeAsync(chatHistory, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            var artifactsJson = response.Content ?? "{}";

            // ================================================================
            // PERSIST ARTIFACTS
            // ================================================================
            
            var artifacts = ParseArtifacts(artifactsJson);
            
            var thought = new Thought
            {
                Model = "ChainOfThought",
                Outcome = $"Generated {artifacts.Count} artifacts",
                IntentId = intent.Id,
                Steps = artifacts.Select(a => $"Created {a.Type}: {a.Path}").ToList()
            };

            await _unitOfWork.Repository<Thought>().AddAsync(thought, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("MAKER: Generated {Count} artifacts for Intent {IntentId}", 
                artifacts.Count, intent.Id);

            return new AgentResult
            {
                Success = true,
                Stage = "Make",
                IntentId = intent.Id,
                Output = artifactsJson,
                Metadata = new Dictionary<string, object>
                {
                    ["ThoughtId"] = thought.Id,
                    ["ArtifactCount"] = artifacts.Count,
                    ["ArtifactTypes"] = artifacts.Select(a => a.Type).Distinct().ToList()
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MAKER: Error executing Intent {IntentId}", intent.Id);

            return new AgentResult
            {
                Success = false,
                Stage = "Make",
                IntentId = intent.Id,
                Error = ex.Message
            };
        }
    }

    // ====================================================================
    // HELPER METHODS
    // ====================================================================

    private async Task<string> BuildContextAsync(Intent intent)
    {
        var context = await _unitOfWork.Repository<Context>()
            .Query(c => c.IntentId == intent.Id)
            .FirstOrDefaultAsync();

        if (context == null)
            return "No additional context available.";

        return $"""
            Background: {string.Join(", ", context.Background)}
            Environment: {string.Join(", ", context.Environment)}
            Dependencies: {string.Join(", ", context.Dependencies)}
            """;
    }

    private async Task<string> GetConstraintsAsync(Intent intent)
    {
        var constraints = await _unitOfWork.Repository<Constraint>()
            .Query(c => c.IntentId == intent.Id)
            .ToListAsync();

        if (!constraints.Any())
            return "No constraints defined.";

        return string.Join("\n", constraints.Select(c => 
            $"- {c.Name}: {string.Join(", ", c.Requirements)}"));
    }

    private List<Artifact> ParseArtifacts(string artifactsJson)
    {
        try
        {
            var schema = JsonSerializer.Deserialize<ArtifactsSchema>(artifactsJson);
            return schema?.Artifacts ?? new List<Artifact>();
        }
        catch
        {
            return new List<Artifact>();
        }
    }

    // ====================================================================
    // SCHEMAS
    // ====================================================================

    private record ArtifactsSchema(
        List<Artifact>? Artifacts,
        string? Summary
    );

    private record Artifact(
        string Type,
        string Path,
        string Content,
        string? Language
    );
}
