using MenuSystem.Domain.Common;

namespace MenuSystem.Domain.Events;

public record MenuItemCreatedEvent(Guid MenuItemId, string Name, Guid CategoryId) : IDomainEvent;
