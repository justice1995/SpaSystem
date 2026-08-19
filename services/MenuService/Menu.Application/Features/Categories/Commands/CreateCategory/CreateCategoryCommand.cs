using MediatR;
using MenuSystem.Application.Common;

namespace MenuSystem.Application.Features.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(string Name, string? Description = null) : IRequest<Result<Guid>>;
