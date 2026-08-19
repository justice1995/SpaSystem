using MenuSystem.Application.Common.Interfaces.Repositories;
using MenuSystem.Domain.Entities;
using MenuSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MenuSystem.Infrastructure.Repositories;

public class MenuItemRepository : IMenuItemRepository
{
    private readonly MenuDbContext _context;

    public MenuItemRepository(MenuDbContext context) => _context = context;

    public Task<MenuItem?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.MenuItems.FirstOrDefaultAsync(mi => mi.Id == id, ct);

    public async Task AddAsync(MenuItem menuItem, CancellationToken ct = default)
        => await _context.MenuItems.AddAsync(menuItem, ct);

    public void Update(MenuItem menuItem)
        => _context.MenuItems.Update(menuItem);

    public void Remove(MenuItem menuItem)
        => _context.MenuItems.Remove(menuItem);
}
