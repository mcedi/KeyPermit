using FluentValidation;

namespace KeyPermit.Application.Keys.Commands;

public sealed class CreateKeyCommandValidator : AbstractValidator<CreateKeyCommand>
{
    public CreateKeyCommandValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.Description)
            .MaximumLength(1000);

        RuleFor(c => c.ImageUrl)
            .MaximumLength(500)
            .Must(BeHttpUrl)
            .When(c => !string.IsNullOrWhiteSpace(c.ImageUrl))
            .WithMessage("Image URL must be a valid http or https address.");

        RuleFor(c => c.Price)
            .GreaterThan(0);

        RuleFor(c => c.ActivationCode)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.KeyCategoryId).NotEmpty();
        RuleFor(c => c.KeyTypeId).NotEmpty();
        RuleFor(c => c.KeyPublisherId).NotEmpty();
    }

    private static bool BeHttpUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}