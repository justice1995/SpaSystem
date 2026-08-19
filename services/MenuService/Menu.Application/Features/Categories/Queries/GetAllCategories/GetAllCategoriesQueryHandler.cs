using MediatR;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.Categories.DTOs;

namespace MenuSystem.Application.Features.Categories.Queries.GetAllCategories;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryDto>>
{
    private readonly ICategoryQuery _query;

    public GetAllCategoriesQueryHandler(ICategoryQuery query) => _query = query;

    public Task<List<CategoryDto>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
        => _query.GetAllAsync(ct);
}
