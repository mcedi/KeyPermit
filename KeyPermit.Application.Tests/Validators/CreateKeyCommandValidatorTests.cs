using FluentValidation.TestHelper;
using KeyPermit.Application.Keys.Commands;

namespace KeyPermit.Application.Tests.Validators;

public class CreateKeyCommandValidatorTests
{
    private readonly CreateKeyCommandValidator _validator = new();

    private static CreateKeyCommand ValidCommand() => new(
        "Windows 11 Pro", "Opis", "https://example.com/img.png", 49.99m,
        "ABCD-1234", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

    [Fact]
    public void Validate_ValidCommand_HasNoErrors()
    {
        var result = _validator.TestValidate(ValidCommand());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_EmptyName_HasError()
    {
        var command = ValidCommand() with { Name = "" };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Fact]
    public void Validate_ZeroPrice_HasError()
    {
        var command = ValidCommand() with { Price = 0 };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Price);
    }

    [Fact]
    public void Validate_FtpImageUrl_HasError()
    {
        var command = ValidCommand() with { ImageUrl = "ftp://example.com/img.png" };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.ImageUrl);
    }
}