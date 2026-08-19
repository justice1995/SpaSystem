using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.MenuItems.Commands.ToggleMenuItemStatus;

public record ToggleMenuItemStatusCommand(Guid Id) : IRequest<Result<bool>>;
