using FluentValidation;

namespace KeyPermit.Application.KeyCategories.Commands.RenameKeyCategory;

public sealed class RenameKeyCategoryCommandValidator : AbstractValidator<RenameKeyCategoryCommand>
{
    public RenameKeyCategoryCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}