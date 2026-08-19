using MenuSystem.Domain.Common;
using MenuSystem.Domain.Events;
using MenuSystem.Domain.ValueObjects;

namespace MenuSystem.Domain.Entities;

public class MenuItem : Entity
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public Price Price { get; private set; } = default!;
    public int DurationMinutes { get; private set; }
    public bool IsActive { get; private set; }
    public string? ImageUrl { get; private set; }
    public Guid CategoryId { get; private set; }

    private MenuItem() { }

    public static MenuItem Create(
        string name,
        Guid categoryId,
        decimal price,
        int durationMinutes,
        string? description = null,
        string? imageUrl = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tên dịch vụ không được rỗng.");
        if (categoryId == Guid.Empty)
            throw new DomainException("CategoryId không hợp lệ.");
        if (durationMinutes <= 0)
            throw new DomainException("Thời gian thực hiện phải lớn hơn 0 phút.");

        var item = new MenuItem
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            Price = Price.Of(price),
            DurationMinutes = durationMinutes,
            IsActive = true,
            ImageUrl = imageUrl,
            CategoryId = categoryId
        };
        item.RaiseDomainEvent(new MenuItemCreatedEvent(item.Id, item.Name, item.CategoryId));
        return item;
    }

    public void Update(string name, decimal price, int durationMinutes, string? description, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tên dịch vụ không được rỗng.");
        if (durationMinutes <= 0)
            throw new DomainException("Thời gian thực hiện phải lớn hơn 0 phút.");

        Name = name.Trim();
        Description = description?.Trim();
        Price = Price.Of(price);
        DurationMinutes = durationMinutes;
        ImageUrl = imageUrl;
    }

    public void Toggle() => IsActive = !IsActive;
}
