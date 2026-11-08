using FluentValidation;

namespace KeyPermit.Application.KeyCategories.Commands.CreateKeyCategory;

public sealed class CreateKeyCategoryCommandValidator : AbstractValidator<CreateKeyCategoryCommand>
{
    public CreateKeyCategoryCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}