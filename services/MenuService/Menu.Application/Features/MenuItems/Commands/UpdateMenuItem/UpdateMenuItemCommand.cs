using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.MenuItems.Commands.UpdateMenuItem;

public record UpdateMenuItemCommand(
    Guid Id,
    string Name,
    decimal Price,
    int DurationMinutes,
    string? Description = null,
    string? ImageUrl = null) : IRequest<Result<bool>>;
