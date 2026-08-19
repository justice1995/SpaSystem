using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.MenuItems.Commands.DeleteMenuItem;

public record DeleteMenuItemCommand(Guid Id) : IRequest<Result<bool>>;
