using FluentValidation;

namespace KeyPermit.Application.KeyPublishers.Commands.CreateKeyPublisher;

public sealed class CreateKeyPublisherCommandValidator : AbstractValidator<CreateKeyPublisherCommand>
{
    public CreateKeyPublisherCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}