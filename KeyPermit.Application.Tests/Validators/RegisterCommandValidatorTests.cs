using FluentValidation.TestHelper;
using KeyPermit.Application.Auth.Commands;

namespace KeyPermit.Application.Tests.Validators;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_HasNoErrors()
    {
        var command = new RegisterCommand("milica@example.com", "Password123");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_InvalidEmail_HasError()
    {
        var command = new RegisterCommand("nije-email", "Password123");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Email);
    }

    [Fact]
    public void Validate_PasswordShorterThan8_HasError()
    {
        var command = new RegisterCommand("milica@example.com", "Pass12");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Password);
    }
}