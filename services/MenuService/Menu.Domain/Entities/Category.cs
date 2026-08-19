using MenuSystem.Domain.Common;
using MenuSystem.Domain.Events;

namespace MenuSystem.Domain.Entities;

public class Category : Entity
{
    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<MenuItem> _menuItems = new();
    public IReadOnlyList<MenuItem> MenuItems => _menuItems.AsReadOnly();

    private Category() { }

    public static Category Create(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tên nhóm dịch vụ không được rỗng2.");

        var category = new Category
        {
            Name = name.Trim(),
            Description = description?.Trim(),
            IsActive = true
        };
        category.RaiseDomainEvent(new CategoryCreatedEvent(category.Id, category.Name));
        return category;
    }

    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Tên nhóm dịch vụ không được rỗng.");

        Name = name.Trim();
        Description = description?.Trim();
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
