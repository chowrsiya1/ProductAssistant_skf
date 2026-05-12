using Microsoft.SemanticKernel;
using ProductAssistant.Application.Interfaces;

public class CachePlugin
{
    private readonly ICacheService _cache;

    public CachePlugin(ICacheService cache)
    {
        _cache = cache;
    }

    [KernelFunction]
    public async Task<string?> Get(string key)
    {
        return await _cache.GetAsync(key);
    }

    [KernelFunction]
    public async Task Set(string key, string value)
    {
        await _cache.SetAsync(key, value);
    }
}