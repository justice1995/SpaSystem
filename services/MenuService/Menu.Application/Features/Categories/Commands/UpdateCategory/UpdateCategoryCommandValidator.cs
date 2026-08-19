using FluentValidation;

namespace MenuSystem.Application.Features.Categories.Commands.UpdateCategory;

public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id không được rỗng.");
        RuleFor(x => x.Name).NotEmpty().WithMessage("Tên nhóm dịch vụ không được rỗng.").MaximumLength(100);
    }
}
