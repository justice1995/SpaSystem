using MediatR;
using MenuSystem.Application.Features.MenuItems.DTOs;

namespace MenuSystem.Application.Features.MenuItems.Queries.GetActiveMenuItems;

public record GetActiveMenuItemsQuery : IRequest<List<MenuItemDto>>;
