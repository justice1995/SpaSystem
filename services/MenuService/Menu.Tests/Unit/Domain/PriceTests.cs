using FluentAssertions;
using MenuSystem.Domain.Common;
using MenuSystem.Domain.ValueObjects;

namespace MenuSystem.Tests.Unit.Domain;

public class PriceTests
{
    [Fact]
    public void Of_WithPositiveAmount_CreatesPrice()
    {
        var price = Price.Of(150_000m);

        price.Amount.Should().Be(150_000m);
    }

    [Fact]
    public void Of_WithZeroAmount_CreatesPrice()
    {
        var price = Price.Of(0m);

        price.Amount.Should().Be(0m);
    }

    [Fact]
    public void Of_WithNegativeAmount_ThrowsDomainException()
    {
        var act = () => Price.Of(-1m);

        act.Should().Throw<DomainException>().WithMessage("*âm*");
    }

    [Fact]
    public void Equals_SameAmount_ReturnsTrue()
    {
        var p1 = Price.Of(100m);
        var p2 = Price.Of(100m);

        p1.Should().Be(p2);
    }

    [Fact]
    public void Equals_DifferentAmount_ReturnsFalse()
    {
        var p1 = Price.Of(100m);
        var p2 = Price.Of(200m);

        p1.Should().NotBe(p2);
    }
}
