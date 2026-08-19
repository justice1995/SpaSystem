using MediatR;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;

namespace MenuSystem.Application.Features.MenuItems.Queries.GetMenuItemsByCategory;

public class GetMenuItemsByCategoryQueryHandler
    : IRequestHandler<GetMenuItemsByCategoryQuery, List<MenuItemDto>>
{
    private readonly IMenuItemQuery _query;

    public GetMenuItemsByCategoryQueryHandler(IMenuItemQuery query) => _query = query;

    public Task<List<MenuItemDto>> Handle(GetMenuItemsByCategoryQuery request, CancellationToken ct)
        => _query.GetByCategoryAsync(request.CategoryId, ct);
}
