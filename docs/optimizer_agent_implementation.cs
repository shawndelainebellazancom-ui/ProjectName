// ============================================================================
// OPTIMIZER AGENT - Uses Semantic Kernel Agent Framework
// Refines successful artifacts for performance, elegance, and anti-fragility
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

public class OptimizerAgent : AgentBase
{
    private readonly ChatCompletionAgent _skAgent;
    private readonly Kernel _kernel;

    public OptimizerAgent(
        IUnitOfWork unitOfWork,
        ILogger<OptimizerAgent> logger,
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
            modelId: "codellama:latest",
            endpoint: new Uri(ollamaEndpoint)
        );
        
        _kernel = builder.Build();

        // ================================================================
        // SK AGENT CONFIGURATION
        // ================================================================
        
        _skAgent = new ChatCompletionAgent
        {
            Name = "OptimizerAgent",
            Instructions = """
                You are the OPTIMIZER in a PMCR-O cognitive architecture.
                
                Your role is to refine VALIDATED artifacts for:
                1. **Performance**: Reduce latency, improve throughput
                2. **Security**: Harden against known attack vectors
                3. **Maintainability**: Improve code clarity and structure
                4. **Anti-Fragility**: Make the system gain from stress
                5. **Cognitive Ascent**: Prepare for meta-level operations
                
                CRITICAL PRINCIPLES:
                - You only optimize artifacts that PASSED validation
                - Optimizations must preserve functionality
                - Every optimization must be measurable
                - Focus on 80/20 optimizations (high impact, low effort)
                
                For each artifact, identify:
                1. **Performance Optimizations**:
                   - Caching opportunities
                   - Database query optimization
                   - Async/await patterns
                   - Resource pooling
                
                2. **Security Hardening**:
                   - Input validation
                   - Rate limiting
                   - Defense in depth
                   - Principle of least privilege
                
                3. **Maintainability Improvements**:
                   - Code deduplication
                   - Better naming
                   - Documentation
                   - Test coverage
                
                4. **Anti-Fragility Enhancements**:
                   - Circuit breakers
                   - Graceful degradation
                   - Self-healing mechanisms
                   - Observability hooks
                
                Output format: JSON
                {
                  "optimizations": [
                    {
                      "artifactPath": "...",
                      "category": "performance|security|maintainability|anti-fragility",
                      "description": "...",
                      "impact": "high|medium|low",
                      "effort": "high|medium|low",
                      "optimizedContent": "..."
                    }
                  ],
                  "metrics": {
                    "estimatedPerformanceGain": "20%",
                    "securityPostureImprovement": "Hardened against XSS, CSRF",
                    "maintainabilityScore": "8/10"
                  },
                  "summary": "Overall optimization assessment"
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
            _logger.LogInformation("OPTIMIZER: Starting optimization for Intent {IntentId}", intent.Id);

            // ================================================================
            // CHECK IF VALIDATION PASSED
            // ================================================================
            
            var checkCycle = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intent.Id && c.Stage == "Check" && c.Status == "Completed")
                .OrderByDescending(c => c.Timestamp)
                .FirstOrDefaultAsync(cancellationToken);

            if (checkCycle == null || 
                checkCycle.Output?["OverallStatus"]?.ToString() != "PASS")
            {
                _logger.LogWarning("OPTIMIZER: Cannot optimize - validation did not pass for Intent {IntentId}", intent.Id);
                
                return new AgentResult
                {
                    Success = false,
                    Stage = "Optimize",
                    IntentId = intent.Id,
                    Error = "Cannot optimize - validation did not pass"
                };
            }

            // ================================================================
            // RETRIEVE VALIDATED ARTIFACTS
            // ================================================================
            
            var makeCycle = await _unitOfWork.Repository<Cycle>()
                .Query(c => c.IntentId == intent.Id && c.Stage == "Make" && c.Status == "Completed")
                .OrderByDescending(c => c.Timestamp)
                .FirstOrDefaultAsync(cancellationToken);

            if (makeCycle == null)
            {
                return new AgentResult
                {
                    Success = false,
                    Stage = "Optimize",
                    IntentId = intent.Id,
                    Error = "No completed Make stage found"
                };
            }

            var artifactsJson = makeCycle.Output?["artifacts"]?.ToString() ?? "{}";

            // ================================================================
            // GATHER OPTIMIZATION CONTEXT
            // ================================================================
            
            var performanceRequirements = await GetPerformanceRequirementsAsync(intent);
            var existingMetrics = await GetExistingMetricsAsync(intent);

            // ================================================================
            // INVOKE SK AGENT FOR OPTIMIZATION
            // ================================================================
            
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage(_skAgent.Instructions);
            chatHistory.AddUserMessage($"""
                INTENT:
                - Goal: {intent.Goal}
                - Scope: {intent.Scope}
                - Level: {intent.Level}
                
                VALIDATED ARTIFACTS:
                {artifactsJson}
                
                VALIDATION RESULTS:
                {JsonSerializer.Serialize(checkCycle.Output)}
                
                PERFORMANCE REQUIREMENTS:
                {performanceRequirements}
                
                EXISTING METRICS:
                {existingMetrics}
                
                Optimize these artifacts for performance, security, maintainability, and anti-fragility.
                Focus on high-impact, low-effort optimizations first.
                """);

            var response = await _skAgent.InvokeAsync(chatHistory, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            var optimizationJson = response.Content ?? "{}";

            // ================================================================
            // PARSE OPTIMIZATIONS
            // ================================================================
            
            var optimization = ParseOptimization(optimizationJson);
            var optimizationCount = optimization?.Optimizations?.Count ?? 0;

            // ================================================================
            // PERSIST OPTIMIZATION RESULTS
            // ================================================================
            
            var thought = new Thought
            {
                Model = "ChainOfThought",
                Outcome = $"Applied {optimizationCount} optimizations",
                IntentId = intent.Id,
                Steps = optimization?.Optimizations?
                    .Select(o => $"{o.Category}: {o.Description}")
                    .ToList() ?? new List<string>()
            };

            await _unitOfWork.Repository<Thought>().AddAsync(thought, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("OPTIMIZER: Applied {Count} optimizations for Intent {IntentId}", 
                optimizationCount, intent.Id);

            return new AgentResult
            {
                Success = true,
                Stage = "Optimize",
                IntentId = intent.Id,
                Output = optimizationJson,
                Metadata = new Dictionary<string, object>
                {
                    ["ThoughtId"] = thought.Id,
                    ["OptimizationCount"] = optimizationCount,
                    ["Categories"] = optimization?.Optimizations?
                        .Select(o => o.Category)
                        .Distinct()
                        .ToList() ?? new List<string>(),
                    ["Metrics"] = optimization?.Metrics ?? new object()
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OPTIMIZER: Error optimizing Intent {IntentId}", intent.Id);

            return new AgentResult
            {
                Success = false,
                Stage = "Optimize",
                IntentId = intent.Id,
                Error = ex.Message
            };
        }
    }

    // ====================================================================
    // HELPER METHODS
    // ====================================================================

    private async Task<string> GetPerformanceRequirementsAsync(Intent intent)
    {
        var constraints = await _unitOfWork.Repository<Constraint>()
            .Query(c => c.IntentId == intent.Id && c.ConstraintType == "performance")
            .ToListAsync();

        if (!constraints.Any())
            return "No performance requirements defined.";

        return string.Join("\n", constraints.Select(c => 
            $"- {c.Name}: {string.Join(", ", c.Requirements)}"));
    }

    private async Task<string> GetExistingMetricsAsync(Intent intent)
    {
        // In a real implementation, this would query telemetry data
        // For now, return placeholder
        return "Metrics collection pending.";
    }

    private OptimizationSchema? ParseOptimization(string optimizationJson)
    {
        try
        {
            return JsonSerializer.Deserialize<OptimizationSchema>(optimizationJson);
        }
        catch
        {
            return null;
        }
    }

    // ====================================================================
    // SCHEMAS
    // ====================================================================

    private record OptimizationSchema(
        List<Optimization>? Optimizations,
        object? Metrics,
        string? Summary
    );

    private record Optimization(
        string ArtifactPath,
        string Category,
        string Description,
        string Impact,
        string Effort,
        string? OptimizedContent
    );
}
