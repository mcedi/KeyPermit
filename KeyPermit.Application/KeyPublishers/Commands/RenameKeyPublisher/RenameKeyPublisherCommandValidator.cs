using FluentValidation;

namespace KeyPermit.Application.KeyPublishers.Commands.RenameKeyPublisher;

public sealed class RenameKeyPublisherCommandValidator : AbstractValidator<RenameKeyPublisherCommand>
{
    public RenameKeyPublisherCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}