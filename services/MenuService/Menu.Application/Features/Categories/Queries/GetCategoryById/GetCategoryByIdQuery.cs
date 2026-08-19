using MediatR;
using MenuSystem.Application.Features.Categories.DTOs;

namespace MenuSystem.Application.Features.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid Id) : IRequest<CategoryDto?>;
