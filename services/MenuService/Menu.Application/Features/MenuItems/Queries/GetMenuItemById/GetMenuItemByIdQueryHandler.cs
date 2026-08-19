using MediatR;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.MenuItems.DTOs;

namespace MenuSystem.Application.Features.MenuItems.Queries.GetMenuItemById;

public class GetMenuItemByIdQueryHandler : IRequestHandler<GetMenuItemByIdQuery, MenuItemDetailDto?>
{
    private readonly IMenuItemQuery _query;

    public GetMenuItemByIdQueryHandler(IMenuItemQuery query) => _query = query;

    public Task<MenuItemDetailDto?> Handle(GetMenuItemByIdQuery request, CancellationToken ct)
        => _query.GetByIdAsync(request.Id, ct);
}
