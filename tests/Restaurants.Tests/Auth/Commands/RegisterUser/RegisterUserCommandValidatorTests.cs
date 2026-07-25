using FluentValidation.TestHelper;
using Restaurants.Application.Auth.Commands.RegisterUser;

namespace Restaurants.Tests.Auth.Commands.RegisterUser;

public class RegisterUserCommandValidatorTests
{
    private static readonly RegisterUserCommandValidator _cut = new();

    private static RegisterUserCommand CreateValidCommand() => new()
    {
        Email = "valid.user@example.com",
        Password = "StrongPassword123!",
        FirstName = "John",
        LastName = "Doe",
        Country = "United States",
        IsOwner = false,
        DateOfBirth = null
    };
    
    [Fact]
    public async Task Validate_ForFullyValidInput_DoesNotHaveAnyValidationErrors()
    {
        // Arrange
        var command = CreateValidCommand();

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("user@")]
    
    public async Task Validate_ForInvalidEmail_HasValidationErrorForEmail(string invalidEmail)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Email = invalidEmail;

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    
    public async Task Validate_ForInvalidPassword_HasValidationErrorForPassword(string invalidPassword)
    {
        // Arrange
        var command = CreateValidCommand();
        command.Password = invalidPassword;

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Theory]
    [InlineData("")]
    [InlineData("John123")]
    [InlineData("John@Doe")]
    
    public async Task Validate_ForInvalidFirstName_HasValidationErrorForFirstName(string invalidFirstName)
    {
        // Arrange
        var command = CreateValidCommand();
        command.FirstName = invalidFirstName;

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Doe!")]
    
    public async Task Validate_ForInvalidLastName_HasValidationErrorForLastName(string invalidLastName)
    {
        // Arrange
        var command = CreateValidCommand();
        command.LastName = invalidLastName;

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.LastName);
    }

    [Fact]
    
    public async Task Validate_ForUnicodeAndValidCharacters_DoesNotHaveAnyValidationErrorsForNames()
    {
        // Arrange
        var command = CreateValidCommand();
        command.FirstName = "Иван";
        command.LastName = "O'Connor-Smith";

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.FirstName);
        result.ShouldNotHaveValidationErrorFor(x => x.LastName);
    }

    [Fact]
    
    public async Task Validate_ForUnsupportedCountry_HasValidationErrorForCountry()
    {
        // Arrange
        var command = CreateValidCommand();
        command.Country = "FakeCountry";

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Country);
    }

    [Fact]
    
    public async Task Validate_WhenIsOwnerAndDateOfBirthIsNull_HasValidationErrorForDateOfBirth()
    {
        // Arrange
        var command = CreateValidCommand();
        command.IsOwner = true;
        command.DateOfBirth = null;

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DateOfBirth);
    }

    [Fact]
    
    public async Task Validate_WhenIsOwnerAndUnderage_HasValidationErrorForDateOfBirth()
    {
        // Arrange
        var command = CreateValidCommand();
        command.IsOwner = true;
        command.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-10));

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DateOfBirth);
    }

    [Fact]
    
    public async Task Validate_WhenIsOwnerAndAdult_DoesNotHaveValidationErrorForDateOfBirth()
    {
        // Arrange
        var command = CreateValidCommand();
        command.IsOwner = true;
        command.DateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-25));

        // Act
        var result = await _cut.TestValidateAsync(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.DateOfBirth);
    }
}