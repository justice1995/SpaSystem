using MediatR;
using MenuSystem.Application.Common;
using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Repositories;

namespace MenuSystem.Application.Features.MenuItems.Commands.UpdateMenuItem;

public class UpdateMenuItemCommandHandler : IRequestHandler<UpdateMenuItemCommand, Result<bool>>
{
    private readonly IMenuItemRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMenuItemCommandHandler(IMenuItemRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(UpdateMenuItemCommand request, CancellationToken ct)
    {
        var item = await _repository.GetByIdAsync(request.Id, ct);
        if (item is null)
            return Result<bool>.Failure(new Error("MenuItem.NotFound", $"Không tìm thấy dịch vụ với Id '{request.Id}'."));

        item.Update(request.Name, request.Price, request.DurationMinutes, request.Description, request.ImageUrl);
        _repository.Update(item);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
