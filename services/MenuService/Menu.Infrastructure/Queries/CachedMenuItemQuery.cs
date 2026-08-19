using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MenuSystem.Infrastructure.Queries;

public class CachedMenuItemQuery : IMenuItemQuery
{
    private readonly IMenuItemQuery _inner;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachedMenuItemQuery> _logger;
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(30);

    public CachedMenuItemQuery(IMenuItemQuery inner, IDistributedCache cache, ILogger<CachedMenuItemQuery> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<MenuItemDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        var key = $"menu:category:{categoryId}:items";
        try
        {
            var cached = await _cache.GetStringAsync(key, ct);
            if (cached is not null)
                return JsonSerializer.Deserialize<List<MenuItemDto>>(cached)!;

            var data = await _inner.GetByCategoryAsync(categoryId, ct);
            await _cache.SetStringAsync(key, JsonSerializer.Serialize(data),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = DefaultTtl }, ct);
            return data;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to direct query for key {Key}", key);
            return await _inner.GetByCategoryAsync(categoryId, ct);
        }
    }

    public async Task<MenuItemDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var key = $"menu:item:{id}:detail";
        try
        {
            var cached = await _cache.GetStringAsync(key, ct);
            if (cached is not null)
                return JsonSerializer.Deserialize<MenuItemDetailDto>(cached);

            var data = await _inner.GetByIdAsync(id, ct);
            if (data is not null)
                await _cache.SetStringAsync(key, JsonSerializer.Serialize(data),
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = DefaultTtl }, ct);
            return data;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to direct query for key {Key}", key);
            return await _inner.GetByIdAsync(id, ct);
        }
    }

    public async Task<List<MenuItemDto>> GetActiveItemsAsync(CancellationToken ct = default)
    {
        const string key = "menu:items:active";
        try
        {
            var cached = await _cache.GetStringAsync(key, ct);
            if (cached is not null)
                return JsonSerializer.Deserialize<List<MenuItemDto>>(cached)!;

            var data = await _inner.GetActiveItemsAsync(ct);
            await _cache.SetStringAsync(key, JsonSerializer.Serialize(data),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = DefaultTtl }, ct);
            return data;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to direct query for key {Key}", key);
            return await _inner.GetActiveItemsAsync(ct);
        }
    }
}
