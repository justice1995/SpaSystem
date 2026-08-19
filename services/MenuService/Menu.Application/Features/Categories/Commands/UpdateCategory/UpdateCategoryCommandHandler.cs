using MediatR;
using MenuSystem.Application.Common;
using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Repositories;

namespace MenuSystem.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, Result<bool>>
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCategoryCommandHandler(ICategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(UpdateCategoryCommand request, CancellationToken ct)
    {
        var category = await _repository.GetByIdAsync(request.Id, ct);
        if (category is null)
            return Result<bool>.Failure(new Error("Category.NotFound", $"Không tìm thấy nhóm dịch vụ với Id '{request.Id}'."));

        category.Update(request.Name, request.Description);
        _repository.Update(category);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
