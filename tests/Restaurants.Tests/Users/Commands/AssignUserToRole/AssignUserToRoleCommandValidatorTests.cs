using Restaurants.Application.Users.Commands.AssignUserToRole;
using Restaurants.Domain.Constants;

namespace Restaurants.Tests.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommandValidatorTests
{
    private readonly AssignUserToRoleCommandValidator _cut;

    public AssignUserToRoleCommandValidatorTests()
    {
        _cut = new AssignUserToRoleCommandValidator();
    }

    [Fact]

    public async Task ValidateAsync_ForInvalidInput_ReturnsFalse()
    {
        //Arrange
        var command = new AssignUserToRoleCommand(TestConstants.ValidId, string.Empty);
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count == 1);
        Assert.Contains(result.Errors, x => x.PropertyName == "Role");
    }

    [Fact]

    public async Task ValidateAsync_ForValidInput_ReturnsTrue()
    {
        //Arrange
        var command = new AssignUserToRoleCommand(TestConstants.ValidId, Roles.Owner);
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.True(result.IsValid);
        Assert.True(result.Errors.Count == 0);
    }
}