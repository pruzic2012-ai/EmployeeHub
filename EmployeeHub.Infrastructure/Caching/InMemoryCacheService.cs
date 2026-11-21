
using System.Text.Json;
using EmployeeHub.Application.Services.Caching;
using Microsoft.Extensions.Caching.Memory;

namespace EmployeeHub.Infrastructure.Caching;

public class InMemoryCacheService : ICacheService
{
    private readonly IMemoryCache _cache;

    // Protects the atomic check-and-set operation.
    private readonly object _acquisitionLock = new();

    public InMemoryCacheService(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<T?> GetAsync<T>(string key)
    {
        if (!_cache.TryGetValue(key, out string? cachedData)
            || cachedData is null)
        {
            return Task.FromResult<T?>(default);
        }

        var result = JsonSerializer.Deserialize<T>(cachedData);

        return Task.FromResult<T?>(result);
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiration)
    {
        if (expiration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiration));

        var serializedData = JsonSerializer.Serialize(value);

        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = expiration
        };

        _cache.Set(key, serializedData, options);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);

        return Task.CompletedTask;
    }

    public Task<bool> TryAcquireAsync(string key, TimeSpan expiration)
    {
        if (expiration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiration));

        lock (_acquisitionLock)
        {
            // Check whether the key already exists.
            if (_cache.TryGetValue(key, out _))
            {
                return Task.FromResult(false);
            }

            // Store the key with an expiration.
            _cache.Set(
                key,
                "1",
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration
                });

            return Task.FromResult(true);
        }
    }
}

