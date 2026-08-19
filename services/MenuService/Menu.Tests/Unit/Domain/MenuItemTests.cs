using FluentAssertions;
using MenuSystem.Domain.Common;
using MenuSystem.Domain.Entities;

namespace MenuSystem.Tests.Unit.Domain;

public class MenuItemTests
{
    [Fact]
    public void Create_WithValidData_ReturnsActiveMenuItem()
    {
        var categoryId = Guid.NewGuid();

        var item = MenuItem.Create("Sơn gel", categoryId, 150_000m, 60);

        item.Name.Should().Be("Sơn gel");
        item.CategoryId.Should().Be(categoryId);
        item.Price.Amount.Should().Be(150_000m);
        item.DurationMinutes.Should().Be(60);
        item.IsActive.Should().BeTrue();
        item.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithOptionalFields_SetsCorrectly()
    {
        var item = MenuItem.Create("Làm móng", Guid.NewGuid(), 200_000m, 90, "Mô tả dịch vụ", "https://img.url");

        item.Description.Should().Be("Mô tả dịch vụ");
        item.ImageUrl.Should().Be("https://img.url");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyName_ThrowsDomainException(string? name)
    {
        var act = () => MenuItem.Create(name!, Guid.NewGuid(), 150_000m, 60);

        act.Should().Throw<DomainException>().WithMessage("*Tên dịch vụ*");
    }

    [Fact]
    public void Create_WithEmptyCategoryId_ThrowsDomainException()
    {
        var act = () => MenuItem.Create("Sơn gel", Guid.Empty, 150_000m, 60);

        act.Should().Throw<DomainException>().WithMessage("*CategoryId*");
    }

    [Fact]
    public void Create_WithZeroDuration_ThrowsDomainException()
    {
        var act = () => MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 0);

        act.Should().Throw<DomainException>().WithMessage("*Thời gian*");
    }

    [Fact]
    public void Create_WithNegativeDuration_ThrowsDomainException()
    {
        var act = () => MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, -1);

        act.Should().Throw<DomainException>().WithMessage("*Thời gian*");
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsDomainException()
    {
        var act = () => MenuItem.Create("Sơn gel", Guid.NewGuid(), -1m, 60);

        act.Should().Throw<DomainException>().WithMessage("*Giá*");
    }

    [Fact]
    public void Create_WithZeroPrice_Succeeds()
    {
        var item = MenuItem.Create("Dịch vụ miễn phí", Guid.NewGuid(), 0m, 30);

        item.Price.Amount.Should().Be(0);
    }

    [Fact]
    public void Create_RaisesDomainEvent()
    {
        var item = MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        item.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Toggle_WhenActive_DeactivatesItem()
    {
        var item = MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        item.Toggle();

        item.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Toggle_WhenInactive_ActivatesItem()
    {
        var item = MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 60);
        item.Toggle();

        item.Toggle();

        item.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Update_WithValidData_UpdatesProperties()
    {
        var item = MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        item.Update("Sơn gel cao cấp", 200_000m, 90, "Mô tả mới", null);

        item.Name.Should().Be("Sơn gel cao cấp");
        item.Price.Amount.Should().Be(200_000m);
        item.DurationMinutes.Should().Be(90);
        item.Description.Should().Be("Mô tả mới");
    }

    [Fact]
    public void Update_WithEmptyName_ThrowsDomainException()
    {
        var item = MenuItem.Create("Sơn gel", Guid.NewGuid(), 150_000m, 60);

        var act = () => item.Update("", 150_000m, 60, null, null);

        act.Should().Throw<DomainException>();
    }
}
