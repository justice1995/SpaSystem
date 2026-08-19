using MenuSystem.Domain.Common;

namespace MenuSystem.Domain.Events;

public record CategoryCreatedEvent(Guid CategoryId, string Name) : IDomainEvent;
