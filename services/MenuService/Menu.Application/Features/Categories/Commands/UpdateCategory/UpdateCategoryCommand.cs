using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.Categories.Commands.UpdateCategory;

public record UpdateCategoryCommand(Guid Id, string Name, string? Description = null) : IRequest<Result<bool>>;
