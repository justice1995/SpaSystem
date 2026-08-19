using MediatR;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;

namespace MenuSystem.Application.Features.MenuItems.Queries.GetActiveMenuItems;

public class GetActiveMenuItemsQueryHandler : IRequestHandler<GetActiveMenuItemsQuery, List<MenuItemDto>>
{
    private readonly IMenuItemQuery _query;

    public GetActiveMenuItemsQueryHandler(IMenuItemQuery query) => _query = query;

    public Task<List<MenuItemDto>> Handle(GetActiveMenuItemsQuery request, CancellationToken ct)
        => _query.GetActiveItemsAsync(ct);
}
