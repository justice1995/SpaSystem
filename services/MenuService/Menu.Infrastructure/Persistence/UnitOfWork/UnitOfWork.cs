using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Infrastructure.Persistence;

namespace MenuSystem.Infrastructure.Persistence.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly MenuDbContext _context;

    public UnitOfWork(MenuDbContext context) => _context = context;

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);
}
