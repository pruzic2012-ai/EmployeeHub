
using EmployeeHub.Infrastructure.Caching;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

namespace EmployeeHub.Api.Tests.Services;

public class InMemoryCacheServiceTests
{
    [Fact]
    public async Task SetAsync_WhenValueIsStored_GetAsyncReturnsValue()
    {
        // Arrange
        using var memoryCache = new MemoryCache(
            new MemoryCacheOptions());

        var service = new InMemoryCacheService(memoryCache);

        var key = "employee:1";
        var value = "John Smith";

        // Act
        await service.SetAsync(
            key,
            value,
            TimeSpan.FromMinutes(5));

        var result = await service.GetAsync<string>(key);

        // Assert
        Assert.Equal(value, result);
    }

    [Fact]
    public async Task RemoveAsync_WhenKeyExists_RemovesValue()
    {
        // Arrange
        using var memoryCache = new MemoryCache(
            new MemoryCacheOptions());

        var service = new InMemoryCacheService(memoryCache);

        await service.SetAsync(
            "employee:1",
            "John Smith",
            TimeSpan.FromMinutes(5));

        // Act
        await service.RemoveAsync("employee:1");

        var result = await service.GetAsync<string>("employee:1");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task TryAcquireAsync_WhenKeyDoesNotExist_ReturnsTrue()
    {
        // Arrange
        using var memoryCache = new MemoryCache(
            new MemoryCacheOptions());

        var service = new InMemoryCacheService(memoryCache);

        // Act
        var result = await service.TryAcquireAsync(
            "idempotency:test",
            TimeSpan.FromMinutes(5));

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task TryAcquireAsync_WhenKeyAlreadyExists_ReturnsFalse()
    {
        // Arrange
        using var memoryCache = new MemoryCache(
            new MemoryCacheOptions());

        var service = new InMemoryCacheService(memoryCache);

        // First acquisition
        var firstResult = await service.TryAcquireAsync(
            "idempotency:test",
            TimeSpan.FromMinutes(5));

        // Act
        var secondResult = await service.TryAcquireAsync(
            "idempotency:test",
            TimeSpan.FromMinutes(5));

        // Assert
        Assert.True(firstResult);
        Assert.False(secondResult);
    }

    [Fact]
    public async Task TryAcquireAsync_WhenLockExpires_AllowsAcquisitionAgain()
    {
        // Arrange
        using var memoryCache = new MemoryCache(
            new MemoryCacheOptions());

        var service = new InMemoryCacheService(memoryCache);

        var key = "idempotency:expiration";

        await service.TryAcquireAsync(
            key,
            TimeSpan.FromMilliseconds(100));

        // Wait for the lock to expire
        await Task.Delay(TimeSpan.FromMilliseconds(250));

        // Act
        var result = await service.TryAcquireAsync(
            key,
            TimeSpan.FromMinutes(5));

        // Assert
        Assert.True(result);
    }
}
