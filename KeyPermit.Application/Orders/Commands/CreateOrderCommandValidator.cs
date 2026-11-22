using FluentValidation;

namespace KeyPermit.Application.Orders.Commands;

public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(c => c.KeyIds)
            .NotEmpty()
            .Must(ids => ids.Count <= 20)
            .WithMessage("An order can contain at most 20 keys.")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Order contains duplicate keys.");

        RuleForEach(c => c.KeyIds).NotEmpty();
    }
}