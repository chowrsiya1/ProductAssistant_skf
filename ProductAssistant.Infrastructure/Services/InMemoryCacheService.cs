using ProductAssistant.Application.Interfaces;

namespace ProductAssistant.Infrastructure.Services;

public class InMemoryCacheService : ICacheService
{
    private readonly Dictionary<string, string> _cache = [];

    public Task<string?> GetAsync(string key)
    {
        _cache.TryGetValue(key, out var value);

        return Task.FromResult(value);
    }

    public Task SetAsync(string key, string value)
    {
        _cache[key] = value;

        return Task.CompletedTask;
    }
}