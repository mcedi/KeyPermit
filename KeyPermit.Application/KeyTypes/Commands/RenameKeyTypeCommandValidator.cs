using FluentValidation;

namespace KeyPermit.Application.KeyTypes.Commands;

public sealed class RenameKeyTypeCommandValidator : AbstractValidator<RenameKeyTypeCommand>
{
    public RenameKeyTypeCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}