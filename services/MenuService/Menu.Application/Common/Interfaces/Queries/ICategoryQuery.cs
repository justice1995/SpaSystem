using MenuSystem.Application.Features.Categories.DTOs;

namespace MenuSystem.Application.Common.Interfaces.Queries;

public interface ICategoryQuery
{
    Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoryDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
}
