// ============================================================================
// PLANNER AGENT - Uses Semantic Kernel Agent Framework
// Generates architectural plans using Tree of Thought
// ============================================================================

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.Application.Agents;

public class PlannerAgent : AgentBase
{
    private readonly ChatCompletionAgent _skAgent;
    private readonly Kernel _kernel;

    public PlannerAgent(
        IUnitOfWork unitOfWork,
        ILogger<PlannerAgent> logger,
        IConfiguration configuration) 
        : base(unitOfWork, logger)
    {
        // ================================================================
        // SEMANTIC KERNEL SETUP
        // ================================================================
        
        var ollamaEndpoint = configuration["OLLAMA_ENDPOINT"] 
            ?? "http://localhost:11434";
        
        var builder = Kernel.CreateBuilder();
        
        // Add Ollama chat completion service
        builder.AddOllamaChatCompletion(
            modelId: "llama3.2:latest", // or your preferred model
            endpoint: new Uri(ollamaEndpoint)
        );
        
        _kernel = builder.Build();

        // ================================================================
        // SK AGENT CONFIGURATION
        // ================================================================
        
        _skAgent = new ChatCompletionAgent
        {
            Name = "PlannerAgent",
            Instructions = """
                You are the PLANNER in a PMCR-O cognitive architecture.
                
                Your role is to analyze an Intent and generate a detailed 
                architectural plan using Tree of Thought reasoning.
                
                For each plan, you MUST:
                1. Explore multiple architectural pathways
                2. Evaluate trade-offs (pros/cons)
                3. Select the optimal pathway
                4. Output a structured plan with clear tasks
                
                Output format: JSON
                {
                  "pathways": [
                    {
                      "name": "Pathway A",
                      "pros": ["..."],
                      "cons": ["..."],
                      "verdict": "Selected/Rejected"
                    }
                  ],
                  "selectedPathway": "...",
                  "tasks": [
                    {"id": 1, "description": "...", "dependencies": []}
                  ]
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
            _logger.LogInformation("PLANNER: Starting execution for Intent {IntentId}", intent.Id);

            // ================================================================
            // COMPILE CONTEXT FROM DOMAIN ENTITIES
            // ================================================================
            
            var context = await BuildContextAsync(intent);
            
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
                
                CONTEXT:
                {context}
                
                Generate a Tree of Thought plan.
                """);

            var response = await _skAgent.InvokeAsync(chatHistory, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            var planJson = response.Content ?? "{}";

            // ================================================================
            // PERSIST RESULT AS THOUGHT
            // ================================================================
            
            var thought = new Thought
            {
                Model = "TreeOfThought",
                Outcome = "Plan generated successfully",
                IntentId = intent.Id,
                Steps = ExtractStepsFromPlan(planJson)
            };

            await _unitOfWork.Repository<Thought>().AddAsync(thought, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("PLANNER: Completed execution for Intent {IntentId}", intent.Id);

            return new AgentResult
            {
                Success = true,
                Stage = "Plan",
                IntentId = intent.Id,
                Output = planJson,
                Metadata = new Dictionary<string, object>
                {
                    ["ThoughtId"] = thought.Id,
                    ["Model"] = thought.Model
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PLANNER: Error executing Intent {IntentId}", intent.Id);

            return new AgentResult
            {
                Success = false,
                Stage = "Plan",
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
        // Fetch related entities from database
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

    private List<string> ExtractStepsFromPlan(string planJson)
    {
        try
        {
            var plan = JsonSerializer.Deserialize<PlanSchema>(planJson);
            return plan?.Tasks?.Select(t => t.Description).ToList() ?? new List<string>();
        }
        catch
        {
            return new List<string> { "Failed to parse plan" };
        }
    }

    // ====================================================================
    // SCHEMA FOR PLAN PARSING
    // ====================================================================

    private record PlanSchema(
        List<Pathway>? Pathways,
        string? SelectedPathway,
        List<TaskItem>? Tasks
    );

    private record Pathway(
        string Name,
        List<string> Pros,
        List<string> Cons,
        string Verdict
    );

    private record TaskItem(
        int Id,
        string Description,
        List<int> Dependencies
    );
}
