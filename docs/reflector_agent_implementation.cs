// ============================================================================
// REFLECTOR AGENT - Uses Semantic Kernel Agent Framework
// Analyzes failures, identifies root causes, generates new intents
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

public class ReflectorAgent : AgentBase
{
    private readonly ChatCompletionAgent _skAgent;
    private readonly Kernel _kernel;

    public ReflectorAgent(
        IUnitOfWork unitOfWork,
        ILogger<ReflectorAgent> logger,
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
            modelId: "llama3.2:latest",
            endpoint: new Uri(ollamaEndpoint)
        );
        
        _kernel = builder.Build();

        // ================================================================
        // SK AGENT CONFIGURATION
        // ================================================================
        
        _skAgent = new ChatCompletionAgent
        {
            Name = "ReflectorAgent",
            Instructions = """
                You are the REFLECTOR in a PMCR-O cognitive architecture.
                
                Your role is to analyze failures, identify root causes, and 
                generate actionable insights for the next iteration.
                
                CRITICAL PRINCIPLE: Failures are not errors—they are MANIFESTATIONS.
                Each failure reveals a gap in understanding, a missing constraint,
                or an incomplete plan. Your job is to transform failures into wisdom.
                
                For each failure, you MUST:
                1. Identify the ROOT CAUSE (not just symptoms)
                2. Classify the failure type (architectural, semantic, security, etc.)
                3. Extract lessons learned
                4. Generate a NEW INTENT for the next cycle
                5. Update constraints to prevent recurrence
                
                Use Chain of Thought reasoning to trace the failure backwards:
                - What was the intended outcome?
                - What actually happened?
                - Where did the divergence occur?
                - Why did it occur? (5 Whys analysis)
                - What needs to change?
                
                Output format: JSON
                {
                  "rootCause": "...",
                  "failureType": "architectural|semantic|security|performance|...",
                  "reasoningSteps": [
                    "Step 1: ...",
                    "Step 2: ..."
                  ],
                  "lessonsLearned": [
                    "Lesson 1: ...",
                    "Lesson 2: ..."
                  ],
                  "newIntent": {
                    "goal": "...",
                    "scope": "...",
                    "level": "Base|Meta|MetaMeta"
                  },
                  "updatedConstraints": [
                    "Constraint 1: ...",
                    "Constraint 2: ..."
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
            _logger.LogInformation("REFLECTOR: Starting reflection for Intent {IntentId}", intent.Id);

            // ================================================================
            // RETRIEVE CHECKER RESULTS
            // ================================================================
            
            var checkCycle = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intent.Id && c.Stage == "Check")
                .OrderByDescending(c => c.Timestamp)
                .FirstOrDefaultAsync(cancellationToken);

            if (checkCycle == null)
            {
                return new AgentResult
                {
                    Success = false,
                    Stage = "Reflect",
                    IntentId = intent.Id,
                    Error = "No Check stage found for this Intent"
                };
            }

            // If Check passed, no reflection needed
            if (checkCycle.Status == "Completed" && 
                checkCycle.Output?.ContainsKey("OverallStatus") == true &&
                checkCycle.Output["OverallStatus"]?.ToString() == "PASS")
            {
                _logger.LogInformation("REFLECTOR: Check passed, no reflection needed for Intent {IntentId}", intent.Id);
                
                return new AgentResult
                {
                    Success = true,
                    Stage = "Reflect",
                    IntentId = intent.Id,
                    Output = JsonSerializer.Serialize(new { message = "No failures to reflect on" }),
                    Metadata = new Dictionary<string, object>
                    {
                        ["ReflectionNeeded"] = false
                    }
                };
            }

            // ================================================================
            // GATHER FULL CYCLE HISTORY
            // ================================================================
            
            var cycleHistory = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intent.Id)
                .OrderBy(c => c.Timestamp)
                .ToListAsync(cancellationToken);

            var historyJson = JsonSerializer.Serialize(cycleHistory.Select(c => new
            {
                c.Stage,
                c.Status,
                Output = c.Output,
                Error = c.Error
            }));

            // ================================================================
            // INVOKE SK AGENT FOR REFLECTION
            // ================================================================
            
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage(_skAgent.Instructions);
            chatHistory.AddUserMessage($"""
                INTENT:
                - Goal: {intent.Goal}
                - Scope: {intent.Scope}
                - Level: {intent.Level}
                
                CYCLE HISTORY:
                {historyJson}
                
                CHECKER VALIDATION:
                {JsonSerializer.Serialize(checkCycle.Output)}
                
                Analyze this failure using Chain of Thought reasoning.
                Identify the root cause and generate a refined intent for the next cycle.
                """);

            var response = await _skAgent.InvokeAsync(chatHistory, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            var reflectionJson = response.Content ?? "{}";

            // ================================================================
            // PARSE REFLECTION AND CREATE NEW INTENT
            // ================================================================
            
            var reflection = ParseReflection(reflectionJson);

            if (reflection?.NewIntent != null)
            {
                var newIntent = new Intent
                {
                    Goal = reflection.NewIntent.Goal,
                    Scope = reflection.NewIntent.Scope,
                    Level = reflection.NewIntent.Level,
                    ParentIntentId = intent.Id,
                    DisplayName = $"Evolved from: {intent.DisplayName}"
                };

                await _unitOfWork.Repository<Intent>().AddAsync(newIntent, cancellationToken);

                // Create updated constraints
                if (reflection.UpdatedConstraints != null)
                {
                    foreach (var constraintDesc in reflection.UpdatedConstraints)
                    {
                        var constraint = new Constraint
                        {
                            Name = $"Evolved Constraint: {constraintDesc[..Math.Min(50, constraintDesc.Length)]}",
                            Description = constraintDesc,
                            ConstraintType = "reflection-derived",
                            IntentId = newIntent.Id
                        };

                        await _unitOfWork.Repository<Constraint>().AddAsync(constraint, cancellationToken);
                    }
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("REFLECTOR: Created new Intent {NewIntentId} from reflection on {IntentId}", 
                    newIntent.Id, intent.Id);
            }

            // ================================================================
            // PERSIST REFLECTION AS THOUGHT
            // ================================================================
            
            var thought = new Thought
            {
                Model = "ChainOfThought",
                Outcome = $"Root cause identified: {reflection?.RootCause ?? "Unknown"}",
                IntentId = intent.Id,
                Steps = reflection?.ReasoningSteps ?? new List<string>()
            };

            await _unitOfWork.Repository<Thought>().AddAsync(thought, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new AgentResult
            {
                Success = true,
                Stage = "Reflect",
                IntentId = intent.Id,
                Output = reflectionJson,
                Metadata = new Dictionary<string, object>
                {
                    ["ThoughtId"] = thought.Id,
                    ["RootCause"] = reflection?.RootCause ?? "Unknown",
                    ["NewIntentCreated"] = reflection?.NewIntent != null,
                    ["LessonsLearned"] = reflection?.LessonsLearned?.Count ?? 0
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "REFLECTOR: Error reflecting on Intent {IntentId}", intent.Id);

            return new AgentResult
            {
                Success = false,
                Stage = "Reflect",
                IntentId = intent.Id,
                Error = ex.Message
            };
        }
    }

    // ====================================================================
    // HELPER METHODS
    // ====================================================================

    private ReflectionSchema? ParseReflection(string reflectionJson)
    {
        try
        {
            return JsonSerializer.Deserialize<ReflectionSchema>(reflectionJson);
        }
        catch
        {
            return null;
        }
    }

    // ====================================================================
    // SCHEMAS
    // ====================================================================

    private record ReflectionSchema(
        string RootCause,
        string FailureType,
        List<string>? ReasoningSteps,
        List<string>? LessonsLearned,
        NewIntentSchema? NewIntent,
        List<string>? UpdatedConstraints
    );

    private record NewIntentSchema(
        string Goal,
        string Scope,
        string Level
    );
}
