using FluentAssertions;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.Categories.DTOs;
using MenuSystem.Application.Features.Categories.Queries.GetAllCategories;
using Moq;

namespace MenuSystem.Tests.Unit.Application.Queries;

public class GetAllCategoriesQueryHandlerTests
{
    private readonly Mock<ICategoryQuery> _queryMock = new();
    private readonly GetAllCategoriesQueryHandler _handler;

    public GetAllCategoriesQueryHandlerTests()
    {
        _handler = new GetAllCategoriesQueryHandler(_queryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenCategoriesExist_ReturnsList()
    {
        var expected = new List<CategoryDto>
        {
            new(Guid.NewGuid(), "Nails", null, true),
            new(Guid.NewGuid(), "Hair", "Dịch vụ tóc", true)
        };
        _queryMock
            .Setup(q => q.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var result = await _handler.Handle(new GetAllCategoriesQuery(), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public async Task Handle_WhenNoCategoriesExist_ReturnsEmptyList()
    {
        _queryMock
            .Setup(q => q.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CategoryDto>());

        var result = await _handler.Handle(new GetAllCategoriesQuery(), CancellationToken.None);

        result.Should().BeEmpty();
    }
}
