using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(Guid Id) : IRequest<Result<bool>>;
