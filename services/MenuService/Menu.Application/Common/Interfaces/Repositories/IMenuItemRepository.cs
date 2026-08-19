using MenuSystem.Domain.Entities;

namespace MenuSystem.Application.Common.Interfaces.Repositories;

public interface IMenuItemRepository
{
    Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(MenuItem menuItem, CancellationToken ct = default);
    void Update(MenuItem menuItem);
    void Remove(MenuItem menuItem);
}
