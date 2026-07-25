using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Users.Commands.RemoveUserFromRole;
using Restaurants.Domain.Common;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Users.Commands.RemoveUserFromRole;

public class RemoveUserFromRoleCommandHandlerTests
{
    private readonly RemoveUserFromRoleCommandHandler _cut;
    private readonly Mock<IUserRepository> _stubUserRepository;

    public RemoveUserFromRoleCommandHandlerTests()
    {
        _stubUserRepository = new Mock<IUserRepository>();
        var dummyLogger = new Mock<ILogger<RemoveUserFromRoleCommandHandler>>();
        
        _cut = new RemoveUserFromRoleCommandHandler(_stubUserRepository.Object, dummyLogger.Object);
    }
    
    [Fact]
    
    public async Task Handle_ForNonExistingUser_ThrowsUserNotFoundException()
    {
        //Arrange
        var command = new RemoveUserFromRoleCommand(TestConstants.ValidId, Roles.Owner);
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(default(User));
        //Act, Assert
        await Assert.ThrowsAsync<UserNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }
    
    [Fact]

    public async Task Handle_ForUnsuccessfulRoleUnassignment_ThrowsIdentityOperationException()
    {
        //Arrange
        var command = new RemoveUserFromRoleCommand(TestConstants.ValidId, Roles.Owner);
        var user = new User();
        var errors = new[] { "Test Error" };
        var result = Result.Failure(errors);
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(user);

        _stubUserRepository.Setup(r => r.RemoveUserFromRoleAsync(user, Roles.Owner))
                           .ReturnsAsync(result);
        //Act, Assert
        var exception = await Assert.ThrowsAsync<IdentityOperationException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
        
        Assert.Multiple(() =>
        {
            Assert.NotNull(exception.Errors);
            Assert.Equal(errors.Length, exception.Errors.Count);
            Assert.All(errors, error => Assert.Contains(error, exception.Errors));
        });
    }
    
}