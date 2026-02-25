using Restaurants.Application.Users.Commands.RemoveUserFromRole;
using Restaurants.Domain.Constants;

namespace Restaurants.Tests.Users.Commands.RemoveUserFromRole;

public class RemoveUserFromRoleCommandValidatorTests
{
    private readonly RemoveUserFromRoleCommandValidator _cut;

    public RemoveUserFromRoleCommandValidatorTests()
    {
        _cut = new RemoveUserFromRoleCommandValidator();
    }
    
    [Fact]
    
    public async Task ValidateAsync_ForInvalidInput_ReturnsFalse()
    {
        //Arrange
        var command = new RemoveUserFromRoleCommand(TestConstants.ValidId, string.Empty);
        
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
        var command = new RemoveUserFromRoleCommand(TestConstants.ValidId, Roles.Owner);
        
        //Act
        var result = await _cut.ValidateAsync(command);
        
        //Assert
        Assert.True(result.IsValid);
        Assert.True(result.Errors.Count == 0);
    }
}