using FluentAssertions;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.Categories.DTOs;
using MenuSystem.Infrastructure.Queries;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text.Json;

namespace MenuSystem.Tests.Unit.Infrastructure.Cache;

public class CachedCategoryQueryTests
{
    private readonly Mock<ICategoryQuery> _innerMock = new();
    private readonly Mock<IDistributedCache> _cacheMock = new();
    private readonly Mock<ILogger<CachedCategoryQuery>> _loggerMock = new();
    private readonly CachedCategoryQuery _sut;

    public CachedCategoryQueryTests()
    {
        _sut = new CachedCategoryQuery(_innerMock.Object, _cacheMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_WhenCacheHit_DoesNotCallInner()
    {
        var cached = JsonSerializer.SerializeToUtf8Bytes(new List<CategoryDto>());
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(cached);

        await _sut.GetAllAsync(CancellationToken.None);

        _innerMock.Verify(q => q.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_WhenCacheMiss_CallsInnerAndSetsCache()
    {
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        _innerMock
            .Setup(q => q.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CategoryDto>());

        await _sut.GetAllAsync(CancellationToken.None);

        _innerMock.Verify(q => q.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
        _cacheMock.Verify(c => c.SetAsync(
            It.IsAny<string>(),
            It.IsAny<byte[]>(),
            It.IsAny<DistributedCacheEntryOptions>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCacheHit_ReturnsCorrectData()
    {
        var id = Guid.NewGuid();
        var expected = new CategoryDto(id, "Nails", null, true);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(expected);
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(bytes);

        var result = await _sut.GetByIdAsync(id, CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
        _innerMock.Verify(q => q.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFoundInInner_DoesNotSetCache()
    {
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        _innerMock
            .Setup(q => q.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CategoryDto?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeNull();
        _cacheMock.Verify(c => c.SetAsync(
            It.IsAny<string>(),
            It.IsAny<byte[]>(),
            It.IsAny<DistributedCacheEntryOptions>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }
}
