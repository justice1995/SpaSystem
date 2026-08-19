using MenuSystem.Domain.Common;

namespace MenuSystem.Domain.ValueObjects;

public class Price
{
    public decimal Amount { get; private set; }

    private Price() { }

    private Price(decimal amount) => Amount = amount;

    public static Price Of(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("Giá không được âm.");
        return new Price(amount);
    }

    public override bool Equals(object? obj) => obj is Price p && Amount == p.Amount;
    public override int GetHashCode() => Amount.GetHashCode();
    public override string ToString() => Amount.ToString("N0");
}
