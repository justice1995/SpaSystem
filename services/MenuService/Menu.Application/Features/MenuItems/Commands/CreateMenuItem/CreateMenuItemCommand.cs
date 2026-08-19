using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.MenuItems.Commands.CreateMenuItem;

public record CreateMenuItemCommand(
    string Name,
    Guid CategoryId,
    decimal Price,
    int DurationMinutes,
    string? Description = null,
    string? ImageUrl = null) : IRequest<Result<Guid>>;
