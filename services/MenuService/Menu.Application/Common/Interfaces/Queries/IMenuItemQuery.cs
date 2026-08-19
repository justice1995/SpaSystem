using MenuSystem.Application.Features.MenuItems.DTOs;

namespace MenuSystem.Application.Common.Interfaces.Queries;

public interface IMenuItemQuery
{
    Task<List<MenuItemDto>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default);
    Task<MenuItemDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<MenuItemDto>> GetActiveItemsAsync(CancellationToken ct = default);
}
