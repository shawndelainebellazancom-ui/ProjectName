// ============================================================================
// FILE: src/ProjectName.Application/Agents/AgentBase.cs
// ============================================================================
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;

namespace ProjectName.Application.Agents;

/// <summary>
/// Generic base for PMCR-O agents.
/// TEntity: input entity fetched from persistence (e.g., Prompt).
/// TOutput: output produced (e.g., plan JSON).
/// Provides caching, retry, and repo fetch.
/// </summary>
public abstract class AgentBase<TEntity, TOutput>
    where TEntity : EntityBase
{
    protected readonly ILogger _logger;
    protected readonly string _agentName;
    protected readonly IDistributedCache _cache;
    protected readonly IUnitOfWork _uow;

    protected AgentBase(ILogger logger, string agentName, IDistributedCache cache, IUnitOfWork uow)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _agentName = agentName ?? throw new ArgumentNullException(nameof(agentName));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    /// <summary>
    /// Execute the agent on an entity ID.
    /// </summary>
    public abstract Task<TOutput> ExecuteAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// Fetch input entity from repository.
    /// </summary>
    protected virtual async Task<TEntity?> FetchEntityAsync(Guid id, CancellationToken ct)
        => await _uow.Repository<TEntity>().GetByIdAsync(id, ct);

    /// <summary>
    /// Retry wrapper with exponential backoff.
    /// </summary>
    protected async Task<TOut> InvokeWithRetry<TOut>(
        Func<Task<TOut>> action,
        int maxRetries = 3,
        TimeSpan? initialDelay = null)
    {
        var delay = initialDelay ?? TimeSpan.FromSeconds(1);
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try { return await action(); }
            catch (Exception ex) when (attempt < maxRetries)
            {
                var backoff = TimeSpan.FromSeconds(Math.Pow(2, attempt - 1));
                _logger.LogWarning(ex, "[{Agent}] Retry {Attempt}/{Max} after {Delay}s",
                    _agentName, attempt, maxRetries, backoff.TotalSeconds);
                await Task.Delay(backoff + delay);
            }
        }
        throw new InvalidOperationException($"{_agentName} failed after {maxRetries} retries.");
    }

    /// <summary>
    /// Cache helpers (string payload).
    /// </summary>
    protected async Task<string?> GetStringCacheAsync(string key, CancellationToken ct)
        => await _cache.GetStringAsync(key, ct);

    protected async Task SetStringCacheAsync(string key, string value, TimeSpan ttl, CancellationToken ct)
        => await _cache.SetStringAsync(
            key, value,
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl },
            ct);

    protected static void ValidateNotNull<T>(T? value, string name) where T : class
    {
        if (value is null) throw new ArgumentNullException(name, $"{name} cannot be null");
    }
}
