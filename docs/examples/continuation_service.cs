// src/ProjectName.Application/Services/ContinuationService.cs
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;
using ProjectName.Domain.ValueObjects;
using StackExchange.Redis;
using System.Text.Json;

namespace ProjectName.Application.Services;

public class ContinuationService : IContinuationService
{
    private readonly IUnitOfWork _uow;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<ContinuationService> _logger;
    private readonly string _jwtSecret;
    private const int MAX_META_LEVEL = 3;
    private const int MAX_CYCLES_PER_INTENT = 10;

    public ContinuationService(
        IUnitOfWork uow,
        IConnectionMultiplexer redis,
        IConfiguration config,
        ILogger<ContinuationService> logger)
    {
        _uow = uow;
        _redis = redis;
        _logger = logger;
        _jwtSecret = config["Pmcro:JwtSecret"] 
            ?? throw new InvalidOperationException("Pmcro:JwtSecret not configured");
    }

    public async Task<ContinuationToken> CreateContinuationAsync(
        Guid cycleId, 
        string targetAgent, 
        string mdcContent, 
        CancellationToken ct = default)
    {
        var cycle = await _uow.Repository<Cycle>().GetByIdAsync(cycleId, ct)
            ?? throw new ArgumentException($"Cycle {cycleId} not found");

        var intent = await _uow.Repository<Intent>().GetByIdAsync(cycle.IntentId, ct)
            ?? throw new ArgumentException($"Intent {cycle.IntentId} not found");

        // Calculate ECI delta (simplified - in production, implement full ECI calculation)
        var previousCycles = await _uow.Repository<Cycle>()
            .FindAsync(c => c.IntentId == cycle.IntentId, ct);
        var eciDelta = CalculateEciDelta(previousCycles);

        // Determine meta level
        var currentMetaLevel = await GetCurrentMetaLevelAsync(cycle.IntentId, ct);
        var nextMetaLevel = cycle.Status == "Locked" ? currentMetaLevel + 1 : currentMetaLevel;

        // Check for termination conditions
        if (nextMetaLevel > MAX_META_LEVEL)
        {
            _logger.LogWarning("Meta level {MetaLevel} exceeds maximum. Escalating to human.", nextMetaLevel);
            await EscalateToHumanAsync(cycle, "Max meta level reached", ct);
            throw new InvalidOperationException("Human escalation required");
        }

        if (previousCycles.Count() >= MAX_CYCLES_PER_INTENT)
        {
            _logger.LogWarning("Intent {IntentId} exceeded max cycles ({Count})", cycle.IntentId, MAX_CYCLES_PER_INTENT);
            await EscalateToHumanAsync(cycle, "Max cycles exceeded", ct);
            throw new InvalidOperationException("Human escalation required");
        }

        var stateHash = ContinuationToken.ComputeStateHash(cycleId, cycle.Output ?? new());

        var token = new ContinuationToken
        {
            CycleId = cycleId.ToString(),
            StateHash = stateHash,
            EciDelta = eciDelta,
            MetaLevel = nextMetaLevel,
            Issuer = "pmcro.orchestrator",
            NextSeed = new ContinuationToken.NextSeedPrompt
            {
                MdcContent = mdcContent,
                TargetAgent = targetAgent,
                IntentId = cycle.IntentId,
                Context = new Dictionary<string, object>
                {
                    ["parent_cycle_id"] = cycleId,
                    ["meta_level"] = nextMetaLevel,
                    ["lock_reason"] = cycle.Error?["reason"]?.ToString() ?? "success_optimization"
                }
            }
        };

        // Store in Redis for validation
        var db = _redis.GetDatabase();
        var jwt = token.ToJwt(_jwtSecret);
        await db.StringSetAsync(
            $"continuation:{cycleId}", 
            jwt, 
            TimeSpan.FromHours(1));

        _logger.LogInformation(
            "Created continuation token for cycle {CycleId}, meta level {MetaLevel}, target agent {Agent}", 
            cycleId, nextMetaLevel, targetAgent);

        return token;
    }

    public async Task<bool> ValidateContinuationAsync(string jwt, CancellationToken ct = default)
    {
        try
        {
            var token = ContinuationToken.FromJwt(jwt, _jwtSecret);
            
            // Verify token exists in Redis (replay protection)
            var db = _redis.GetDatabase();
            var storedJwt = await db.StringGetAsync($"continuation:{token.CycleId}");
            
            if (storedJwt.IsNullOrEmpty || storedJwt != jwt)
            {
                _logger.LogWarning("Invalid or replayed continuation token for cycle {CycleId}", token.CycleId);
                return false;
            }

            // Verify cycle exists and matches state hash
            if (!Guid.TryParse(token.CycleId, out var cycleId))
                return false;

            var cycle = await _uow.Repository<Cycle>().GetByIdAsync(cycleId, ct);
            if (cycle == null)
                return false;

            var computedHash = ContinuationToken.ComputeStateHash(cycleId, cycle.Output ?? new());
            if (computedHash != token.StateHash)
            {
                _logger.LogWarning("State hash mismatch for cycle {CycleId}", token.CycleId);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Token validation failed");
            return false;
        }
    }

    public async Task<Guid> ExecuteContinuationAsync(string jwt, CancellationToken ct = default)
    {
        if (!await ValidateContinuationAsync(jwt, ct))
            throw new UnauthorizedAccessException("Invalid continuation token");

        var token = ContinuationToken.FromJwt(jwt, _jwtSecret);

        // Create new Prompt from the meta-seed
        var newPrompt = new Prompt
        {
            IntentId = token.NextSeed.IntentId,
            PersonaId = GetPersonaIdForAgent(token.NextSeed.TargetAgent),
            CompiledPrompt = token.NextSeed.MdcContent,
            Version = $"meta-{token.MetaLevel}.0.0",
            DisplayName = $"Auto-generated meta^{token.MetaLevel} prompt"
        };

        await _uow.Repository<Prompt>().AddAsync(newPrompt, ct);

        // Create new Cycle
        var newCycle = new Cycle
        {
            Stage = token.NextSeed.TargetAgent,
            Status = "Started",
            IntentId = token.NextSeed.IntentId,
            PromptId = newPrompt.Id,
            ParentCycleId = Guid.Parse(token.CycleId),
            Input = token.NextSeed.Context
        };

        await _uow.Repository<Cycle>().AddAsync(newCycle, ct);
        await _uow.SaveChangesAsync(ct);

        // Consume the token (delete from Redis to prevent replay)
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync($"continuation:{token.CycleId}");

        _logger.LogInformation(
            "Executed continuation: Created cycle {NewCycleId} from parent {ParentCycleId}, meta level {MetaLevel}",
            newCycle.Id, token.CycleId, token.MetaLevel);

        return newCycle.Id;
    }

    public async Task<int> GetCurrentMetaLevelAsync(Guid intentId, CancellationToken ct = default)
    {
        var cycles = await _uow.Repository<Cycle>()
            .FindAsync(c => c.IntentId == intentId, ct);

        // Parse meta level from prompt versions
        var maxMetaLevel = 0;
        foreach (var cycle in cycles)
        {
            if (cycle.PromptId.HasValue)
            {
                var prompt = await _uow.Repository<Prompt>()
                    .GetByIdAsync(cycle.PromptId.Value, ct);
                
                if (prompt?.Version?.StartsWith("meta-") == true)
                {
                    var parts = prompt.Version.Split('-', '.');
                    if (parts.Length > 1 && int.TryParse(parts[1], out var level))
                    {
                        maxMetaLevel = Math.Max(maxMetaLevel, level);
                    }
                }
            }
        }

        return maxMetaLevel;
    }

    private double CalculateEciDelta(IEnumerable<Cycle> cycles)
    {
        // Simplified ECI calculation
        // In production: implement full Emergent Capability Index algorithm
        var successCount = cycles.Count(c => c.Status == "Completed");
        var totalCount = cycles.Count();
        
        return totalCount == 0 ? 0 : (double)successCount / totalCount * 10;
    }

    private async Task EscalateToHumanAsync(Cycle cycle, string reason, CancellationToken ct)
    {
        // Create human escalation record
        cycle.Metadata["escalation"] = new Dictionary<string, object>
        {
            ["reason"] = reason,
            ["timestamp"] = DateTime.UtcNow,
            ["cycle_id"] = cycle.Id,
            ["requires_human_intervention"] = true
        };

        _uow.Repository<Cycle>().Update(cycle);
        await _uow.SaveChangesAsync(ct);

        // In production: send notification via SignalR, email, etc.
        _logger.LogCritical(
            "HUMAN ESCALATION: Cycle {CycleId}, Intent {IntentId}, Reason: {Reason}",
            cycle.Id, cycle.IntentId, reason);
    }

    private Guid GetPersonaIdForAgent(string agentName)
    {
        // Map agent names to persona IDs (from AppDbContext seed data)
        return agentName.ToLowerInvariant() switch
        {
            "planner" => Guid.Parse("11111111-1111-1111-1111-111111111111"),
            "maker" => Guid.Parse("22222222-2222-2222-2222-222222222222"),
            "checker" => Guid.Parse("33333333-3333-3333-3333-333333333333"),
            "reflector" => Guid.Parse("44444444-4444-4444-4444-444444444444"),
            "optimizer" => Guid.Parse("55555555-5555-5555-5555-555555555555"),
            "orchestrator" => Guid.Parse("66666666-6666-6666-6666-666666666666"),
            _ => throw new ArgumentException($"Unknown agent: {agentName}")
        };
    }
}
