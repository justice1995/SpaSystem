using Dapper;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;
using System.Data;

namespace MenuSystem.Infrastructure.Queries;

public class MenuItemQuery : IMenuItemQuery
{
    private readonly IDbConnection _db;

    public MenuItemQuery(IDbConnection db) => _db = db;

    public async Task<List<MenuItemDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default)
    {
        const string sql = """
            SELECT mi.Id, mi.Name, mi.Description, mi.Price, mi.DurationMinutes,
                   mi.IsActive, mi.ImageUrl, mi.CategoryId
            FROM MenuItems mi
            WHERE mi.CategoryId = @CategoryId AND mi.IsActive = 1
            ORDER BY mi.Name
            """;

        var result = await _db.QueryAsync<MenuItemDto>(sql, new { CategoryId = categoryId });
        return result.AsList();
    }

    public async Task<MenuItemDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT mi.Id, mi.Name, mi.Description, mi.Price, mi.DurationMinutes,
                   mi.IsActive, mi.ImageUrl, mi.CategoryId, c.Name AS CategoryName
            FROM MenuItems mi
            INNER JOIN Categories c ON c.Id = mi.CategoryId
            WHERE mi.Id = @Id
            """;

        var result = await _db.QueryFirstOrDefaultAsync<MenuItemDetailDto>(sql, new { Id = id });
        return result;
    }

    public async Task<List<MenuItemDto>> GetActiveItemsAsync(CancellationToken ct = default)
    {
        const string sql = """
            SELECT mi.Id, mi.Name, mi.Description, mi.Price, mi.DurationMinutes,
                   mi.IsActive, mi.ImageUrl, mi.CategoryId
            FROM MenuItems mi
            WHERE mi.IsActive = 1
            ORDER BY mi.CategoryId, mi.Name
            """;

        var result = await _db.QueryAsync<MenuItemDto>(sql);
        return result.AsList();
    }
}
