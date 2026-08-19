using FluentAssertions;
using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Repositories;
using MenuSystem.Application.Features.MenuItems.Commands.CreateMenuItem;
using MenuSystem.Domain.Entities;
using Moq;

namespace MenuSystem.Tests.Unit.Application.Commands;

public class CreateMenuItemCommandHandlerTests
{
    private readonly Mock<IMenuItemRepository> _menuItemRepoMock = new();
    private readonly Mock<ICategoryRepository> _categoryRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly CreateMenuItemCommandHandler _handler;

    public CreateMenuItemCommandHandlerTests()
    {
        _handler = new CreateMenuItemCommandHandler(
            _menuItemRepoMock.Object,
            _categoryRepoMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSuccessWithNewId()
    {
        var categoryId = Guid.NewGuid();
        _categoryRepoMock
            .Setup(r => r.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Category.Create("Nails"));
        var command = new CreateMenuItemCommand("Sơn gel", categoryId, 150_000m, 60);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        _menuItemRepoMock.Verify(r => r.AddAsync(It.IsAny<MenuItem>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCategoryNotFound_ReturnsFailure()
    {
        _categoryRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Category?)null);
        var command = new CreateMenuItemCommand("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("Category.NotFound");
        _menuItemRepoMock.Verify(r => r.AddAsync(It.IsAny<MenuItem>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrows_PropagatesException()
    {
        var categoryId = Guid.NewGuid();
        _categoryRepoMock
            .Setup(r => r.GetByIdAsync(categoryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Category.Create("Nails"));
        _menuItemRepoMock
            .Setup(r => r.AddAsync(It.IsAny<MenuItem>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB error"));

        var act = () => _handler.Handle(
            new CreateMenuItemCommand("Sơn gel", categoryId, 150_000m, 60), CancellationToken.None);

        await act.Should().ThrowAsync<Exception>().WithMessage("DB error");
    }
}
