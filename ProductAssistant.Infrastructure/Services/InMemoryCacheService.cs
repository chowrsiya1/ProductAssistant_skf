using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using ProductAssistant.Application.Interfaces;

public class InMemoryCacheService : ICacheService
{
    private readonly ConcurrentDictionary<string, string> _cache = new();
    private readonly ILogger<InMemoryCacheService> _logger;

    public InMemoryCacheService(ILogger<InMemoryCacheService> logger)
    {
        _logger = logger;
    }

    public Task<string?> GetAsync(string key)
    {
        _cache.TryGetValue(key, out var value);

        _logger.LogInformation("CACHE GET: {Key} => {Value}", key, value);

        return Task.FromResult(value);
    }

    public Task SetAsync(string key, string value)
    {
        _cache[key] = value;

        _logger.LogInformation("CACHE SET: {Key}", key);

        return Task.CompletedTask;
    }
}