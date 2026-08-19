using MediatR;
using MenuSystem.Application.Common.Interfaces.Queries;
using MenuSystem.Application.Features.Categories.DTOs;

namespace MenuSystem.Application.Features.Categories.Queries.GetCategoryById;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryDto?>
{
    private readonly ICategoryQuery _query;

    public GetCategoryByIdQueryHandler(ICategoryQuery query) => _query = query;

    public Task<CategoryDto?> Handle(GetCategoryByIdQuery request, CancellationToken ct)
        => _query.GetByIdAsync(request.Id, ct);
}
