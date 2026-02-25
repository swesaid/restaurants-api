using Restaurants.Application.Users.Commands.UpdateCurrentUser;

namespace Restaurants.Tests.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandValidatorTests
{
    private readonly UpdateCurrentUserCommandValidator _cut;

    public UpdateCurrentUserCommandValidatorTests()
    {
        _cut = new UpdateCurrentUserCommandValidator();
    }

    [Fact]

    public async Task ValidateAsync_ForInvalidInputData_ShouldReturnFalse()
    {
        //Arrange
        var command = new UpdateCurrentUserCommand
        {
            UserId = TestConstants.ValidId, 
            DateOfBirth = new DateOnly(2009, 1, 1),
            Country = "InvalidCountryName"
        };

        var expectedProperties = new[] {"DateOfBirth", "Country"};
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.False(result.IsValid);
            Assert.NotEmpty(result.Errors);
            Assert.All(expectedProperties, property => Assert.Contains(result.Errors, e => e.PropertyName == property));
        });
    }
    
    [Fact]

    public async Task ValidateAsync_ForValidInputData_ShouldReturnTrue()
    {
        //Arrange
        var command = new UpdateCurrentUserCommand
        {
            UserId = TestConstants.ValidId, 
            DateOfBirth = new DateOnly(2008, 1, 1),
            Country = "United Kingdom"
        };
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        });
    }
}