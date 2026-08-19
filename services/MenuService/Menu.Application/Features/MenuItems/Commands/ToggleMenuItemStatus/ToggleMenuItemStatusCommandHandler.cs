using MediatR;
using MenuSystem.Application.Common;
using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Repositories;

namespace MenuSystem.Application.Features.MenuItems.Commands.ToggleMenuItemStatus;

public class ToggleMenuItemStatusCommandHandler : IRequestHandler<ToggleMenuItemStatusCommand, Result<bool>>
{
    private readonly IMenuItemRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ToggleMenuItemStatusCommandHandler(IMenuItemRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(ToggleMenuItemStatusCommand request, CancellationToken ct)
    {
        var item = await _repository.GetByIdAsync(request.Id, ct);
        if (item is null)
            return Result<bool>.Failure(new Error("MenuItem.NotFound", $"Không tìm thấy dịch vụ với Id '{request.Id}'."));

        item.Toggle();
        _repository.Update(item);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
