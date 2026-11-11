using FluentValidation;

namespace KeyPermit.Application.KeyTypes.Commands;

public sealed class CreateKeyTypeCommandValidator : AbstractValidator<CreateKeyTypeCommand>
{
    public CreateKeyTypeCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}