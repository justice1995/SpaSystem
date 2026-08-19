using MediatR;
using MenuSystem.Application.Features.MenuItems.DTOs;

namespace MenuSystem.Application.Features.MenuItems.Queries.GetMenuItemsByCategory;

public record GetMenuItemsByCategoryQuery(Guid CategoryId) : IRequest<List<MenuItemDto>>;
