using MediatR;
using MenuSystem.Application.Common;
using MenuSystem.Application.Common.Interfaces;
using MenuSystem.Application.Common.Interfaces.Repositories;

namespace MenuSystem.Application.Features.MenuItems.Commands.DeleteMenuItem;

public class DeleteMenuItemCommandHandler : IRequestHandler<DeleteMenuItemCommand, Result<bool>>
{
    private readonly IMenuItemRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMenuItemCommandHandler(IMenuItemRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(DeleteMenuItemCommand request, CancellationToken ct)
    {
        var item = await _repository.GetByIdAsync(request.Id, ct);
        if (item is null)
            return Result<bool>.Failure(new Error("MenuItem.NotFound", $"Không tìm thấy dịch vụ với Id '{request.Id}'."));

        _repository.Remove(item);
        await _unitOfWork.SaveChangesAsync(ct);

        return Result<bool>.Success(true);
    }
}
