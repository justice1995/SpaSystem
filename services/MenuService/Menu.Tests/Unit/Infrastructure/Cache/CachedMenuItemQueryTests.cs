using FluentAssertions;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;
using MenuSystem.Infrastructure.Queries;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text.Json;

namespace MenuSystem.Tests.Unit.Infrastructure.Cache;

public class CachedMenuItemQueryTests
{
    private readonly Mock<IMenuItemQuery> _innerMock = new();
    private readonly Mock<IDistributedCache> _cacheMock = new();
    private readonly Mock<ILogger<CachedMenuItemQuery>> _loggerMock = new();
    private readonly CachedMenuItemQuery _sut;

    public CachedMenuItemQueryTests()
    {
        _sut = new CachedMenuItemQuery(_innerMock.Object, _cacheMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetByCategoryAsync_WhenCacheHit_DoesNotCallInner()
    {
        var categoryId = Guid.NewGuid();
        var cachedData = new List<MenuItemDto>();
        var bytes = JsonSerializer.SerializeToUtf8Bytes(cachedData);
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(bytes);

        await _sut.GetByCategoryAsync(categoryId, CancellationToken.None);

        _innerMock.Verify(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByCategoryAsync_WhenCacheMiss_CallsInnerAndSetsCache()
    {
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        _innerMock
            .Setup(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MenuItemDto>());

        await _sut.GetByCategoryAsync(Guid.NewGuid(), CancellationToken.None);

        _innerMock.Verify(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
        _cacheMock.Verify(c => c.SetAsync(
            It.IsAny<string>(),
            It.IsAny<byte[]>(),
            It.IsAny<DistributedCacheEntryOptions>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByCategoryAsync_WhenCacheHit_ReturnsCorrectData()
    {
        var categoryId = Guid.NewGuid();
        var expected = new List<MenuItemDto>
        {
            new(Guid.NewGuid(), "Sơn gel", null, 150_000m, 60, true, null, categoryId)
        };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(expected);
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(bytes);

        var result = await _sut.GetByCategoryAsync(categoryId, CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task GetActiveItemsAsync_WhenCacheMiss_CallsInnerAndSetsCache()
    {
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        _innerMock
            .Setup(q => q.GetActiveItemsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MenuItemDto>());

        await _sut.GetActiveItemsAsync(CancellationToken.None);

        _innerMock.Verify(q => q.GetActiveItemsAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
