using MenuSystem.Application.Common.Interfaces.Repositories;
using MenuSystem.Domain.Entities;
using MenuSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MenuSystem.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly MenuDbContext _context;

    public CategoryRepository(MenuDbContext context) => _context = context;

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AddAsync(Category category, CancellationToken ct = default)
        => await _context.Categories.AddAsync(category, ct);

    public void Update(Category category)
        => _context.Categories.Update(category);

    public void Remove(Category category)
        => _context.Categories.Remove(category);
}
