using FluentAssertions;
using MenuSystem.Domain.Common;
using MenuSystem.Domain.Entities;

namespace MenuSystem.Tests.Unit.Domain;

public class CategoryTests
{
    [Fact]
    public void Create_WithValidName_ReturnsActiveCategory()
    {
        var category = Category.Create("Nails");

        category.Name.Should().Be("Nails");
        category.IsActive.Should().BeTrue();
        category.Id.Should().NotBeEmpty();
        category.Description.Should().BeNull();
    }

    [Fact]
    public void Create_WithDescription_SetsDescription()
    {
        var category = Category.Create("Hair", "Các dịch vụ tóc");

        category.Description.Should().Be("Các dịch vụ tóc");
    }

    [Fact]
    public void Create_TrimsWhitespace()
    {
        var category = Category.Create("  Nails  ");

        category.Name.Should().Be("Nails");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Create_WithEmptyName_ThrowsDomainException(string? name)
    {
        var act = () => Category.Create(name!);

        act.Should().Throw<DomainException>().WithMessage("*Tên nhóm*");
    }

    [Fact]
    public void Create_RaisesDomainEvent()
    {
        var category = Category.Create("Nails");

        category.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Deactivate_SetsIsActiveFalse()
    {
        var category = Category.Create("Nails");

        category.Deactivate();

        category.IsActive.Should().BeFalse();
    }

    [Fact]
    public void Activate_SetsIsActiveTrue()
    {
        var category = Category.Create("Nails");
        category.Deactivate();

        category.Activate();

        category.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Update_WithValidData_UpdatesProperties()
    {
        var category = Category.Create("Nails");

        category.Update("Nail Art", "Các dịch vụ nail nghệ thuật");

        category.Name.Should().Be("Nail Art");
        category.Description.Should().Be("Các dịch vụ nail nghệ thuật");
    }

    [Fact]
    public void Update_WithEmptyName_ThrowsDomainException()
    {
        var category = Category.Create("Nails");

        var act = () => category.Update("", null);

        act.Should().Throw<DomainException>();
    }
}
