using FluentValidation.TestHelper;
using KeyPermit.Application.Orders.Commands;

namespace KeyPermit.Application.Tests.Validators;

public class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidKeyIds_HasNoErrors()
    {
        var command = new CreateOrderCommand([Guid.NewGuid(), Guid.NewGuid()]);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyList_HasError()
    {
        var command = new CreateOrderCommand([]);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.KeyIds);
    }

    [Fact]
    public void Validate_MoreThan20Keys_HasError()
    {
        var ids = Enumerable.Range(0, 21).Select(_ => Guid.NewGuid()).ToList();
        var command = new CreateOrderCommand(ids);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.KeyIds)
              .WithErrorMessage("An order can contain at most 20 keys.");
    }

    [Fact]
    public void Validate_DuplicateKeys_HasError()
    {
        var id = Guid.NewGuid();
        var command = new CreateOrderCommand([id, id]);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.KeyIds)
              .WithErrorMessage("Order contains duplicate keys.");
    }
}