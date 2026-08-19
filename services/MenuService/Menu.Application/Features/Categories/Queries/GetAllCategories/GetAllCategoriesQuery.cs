using MediatR;
using MenuSystem.Application.Features.Categories.DTOs;

namespace MenuSystem.Application.Features.Categories.Queries.GetAllCategories;

public record GetAllCategoriesQuery : IRequest<List<CategoryDto>>;
