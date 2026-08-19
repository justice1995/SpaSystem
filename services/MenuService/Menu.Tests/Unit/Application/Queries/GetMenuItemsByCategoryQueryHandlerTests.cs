using FluentAssertions;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;
using MenuSystem.Application.Features.MenuItems.Queries.GetMenuItemsByCategory;
using Moq;

namespace MenuSystem.Tests.Unit.Application.Queries;

public class GetMenuItemsByCategoryQueryHandlerTests
{
    private readonly Mock<IMenuItemQuery> _queryMock = new();
    private readonly GetMenuItemsByCategoryQueryHandler _handler;

    public GetMenuItemsByCategoryQueryHandlerTests()
    {
        _handler = new GetMenuItemsByCategoryQueryHandler(_queryMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCategoryId_ReturnsDtoList()
    {
        var categoryId = Guid.NewGuid();
        var expected = new List<MenuItemDto>
        {
            new(Guid.NewGuid(), "Sơn gel", null, 150_000m, 60, true, null, categoryId)
        };
        _queryMock
            .Setup(q => q.GetByCategoryAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await _handler.Handle(new GetMenuItemsByCategoryQuery(categoryId), CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Handle_WhenCategoryHasNoItems_ReturnsEmptyList()
    {
        _queryMock
            .Setup(q => q.GetByCategoryAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<MenuItemDto>());

        var result = await _handler.Handle(
            new GetMenuItemsByCategoryQuery(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
