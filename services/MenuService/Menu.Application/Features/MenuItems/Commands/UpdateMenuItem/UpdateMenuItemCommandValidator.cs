using FluentValidation;

namespace MenuSystem.Application.Features.MenuItems.Commands.UpdateMenuItem;

public class UpdateMenuItemCommandValidator : AbstractValidator<UpdateMenuItemCommand>
{
    public UpdateMenuItemCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id không được rỗng.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên dịch vụ không được rỗng.").MaximumLength(200);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).WithMessage("Giá không được âm.");
        RuleFor(x => x.DurationMinutes).GreaterThan(0).WithMessage("Thời gian thực hiện phải lớn hơn 0 phút.");
    }
}
