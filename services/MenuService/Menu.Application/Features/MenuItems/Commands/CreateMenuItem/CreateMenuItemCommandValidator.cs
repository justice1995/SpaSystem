using FluentValidation;

namespace MenuSystem.Application.Features.MenuItems.Commands.CreateMenuItem;

public class CreateMenuItemCommandValidator : AbstractValidator<CreateMenuItemCommand>
{
    public CreateMenuItemCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên dịch vụ không được rỗng.")
            .MaximumLength(200).WithMessage("Tên dịch vụ tối đa 200 ký tự.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("CategoryId không được rỗng.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Giá không được âm.");

        RuleFor(x => x.DurationMinutes)
            .GreaterThan(0).WithMessage("Thời gian thực hiện phải lớn hơn 0 phút.");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Mô tả tối đa 500 ký tự.")
            .When(x => x.Description is not null);
    }
}
