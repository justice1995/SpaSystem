using Dapper;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.Categories.DTOs;
using System.Data;

namespace MenuSystem.Infrastructure.Queries;

public class CategoryQuery : ICategoryQuery
{
    private readonly IDbConnection _db;

    public CategoryQuery(IDbConnection db) => _db = db;

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = """
            SELECT Id, Name, Description, IsActive
            FROM Categories
            ORDER BY Name
            """;

        var result = await _db.QueryAsync<CategoryDto>(sql);
        return result.AsList();
    }

    public async Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        const string sql = """
            SELECT Id, Name, Description, IsActive
            FROM Categories
            WHERE Id = @Id
            """;

        return await _db.QueryFirstOrDefaultAsync<CategoryDto>(sql, new { Id = id });
    }
}
