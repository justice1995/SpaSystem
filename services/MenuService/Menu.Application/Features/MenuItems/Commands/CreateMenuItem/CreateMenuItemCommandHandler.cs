using MediatR;
using MenuSystem.Application.Common;
using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Repositories;
using MenuSystem.Domain.Entities;

namespace MenuSystem.Application.Features.MenuItems.Commands.CreateMenuItem;

public class CreateMenuItemCommandHandler : IRequestHandler<CreateMenuItemCommand, Result<Guid>>
{
    private readonly IMenuItemRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMenuItemCommandHandler(
        IMenuItemRepository repository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(CreateMenuItemCommand request, CancellationToken ct)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
            return Result<Guid>.Failure(new Error("Category.NotFound", $"Không tìm thấy nhóm dịch vụ với Id '{request.CategoryId}'."));

        var item = MenuItem.Create(
            request.Name,
            request.CategoryId,
            request.Price,
            request.DurationMinutes,
            request.Description,
            request.ImageUrl);

        await _repository.AddAsync(item, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<Guid>.Success(item.Id);
    }
}
