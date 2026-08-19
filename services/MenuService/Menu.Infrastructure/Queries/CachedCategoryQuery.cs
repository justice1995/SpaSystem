using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.Categories.DTOs;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace MenuSystem.Infrastructure.Queries;

public class CachedCategoryQuery : ICategoryQuery
{
    private readonly ICategoryQuery _inner;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachedCategoryQuery> _logger;
    private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(60);

    public CachedCategoryQuery(ICategoryQuery inner, IDistributedCache cache, ILogger<CachedCategoryQuery> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        const string key = "menu:categories:all";
        try
        {
            var cached = await _cache.GetStringAsync(key, ct);
            if (cached is not null)
                return JsonSerializer.Deserialize<List<CategoryDto>>(cached)!;

            var data = await _inner.GetAllAsync(ct);
            await _cache.SetStringAsync(key, JsonSerializer.Serialize(data),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = DefaultTtl }, ct);
            return data;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Redis unavailable, falling back to direct query for key {Key}", key);
            return await _inner.GetAllAsync(ct);
        }
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var key = $"menu:category:{id}:detail";
        try
        {
            var cached = await _cache.GetStringAsync(key, ct);
            if (cached is not null)
                return JsonSerializer.Deserialize<CategoryDto>(cached);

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
}
