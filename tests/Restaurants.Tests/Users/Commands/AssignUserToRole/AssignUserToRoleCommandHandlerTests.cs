using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Users.Commands.AssignUserToRole;
using Restaurants.Application.Users.DTO;
using Restaurants.Domain.Common;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommandHandlerTests
{
    private readonly AssignUserToRoleCommandHandler _cut;
    private readonly Mock<IUserRepository> _stubUserRepository;

    public AssignUserToRoleCommandHandlerTests()
    {
        _stubUserRepository = new Mock<IUserRepository>();
        var dummyLogger = new Mock<ILogger<AssignUserToRoleCommandHandler>>();
        
        _cut = new AssignUserToRoleCommandHandler(_stubUserRepository.Object, dummyLogger.Object);
    }
    
    [Fact]

    public async Task Handle_ForNonExistingUser_ThrowsUserNotFoundException()
    {
        //Arrange
        var command = new AssignUserToRoleCommand(TestConstants.ValidId, Roles.Owner);
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(default(User));
        //Act, Assert
        await Assert.ThrowsAsync<UserNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }

    [Fact]

    public async Task Handle_ForUnsuccessfulRoleAssignment_ThrowsIdentityOperationException()
    {
        //Arrange
        var command = new AssignUserToRoleCommand(TestConstants.ValidId, Roles.Owner);
        var user = new User();
        var errors = new[] { "Test Error" };
        var result = Result.Failure(errors);
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(user);

        _stubUserRepository.Setup(r => r.AssignUserToRoleAsync(user, Roles.Owner))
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
    
    [Fact]

    public async Task Handle_ForSuccessfulRoleAssignment_ReturnsDto()
    {
        //Arrange
        var command = new AssignUserToRoleCommand(TestConstants.ValidId, Roles.Owner);
        var user = new User {Email = "test@test.com"};
        var result = Result.Success();
        var expectedRoles = new[] { Roles.User, Roles.Owner };
        var expectedDto = new AssignUserToRoleDto(user.Email, expectedRoles);
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(user);

        _stubUserRepository.Setup(r => r.AssignUserToRoleAsync(user, Roles.Owner))
                           .ReturnsAsync(result);
        
        _stubUserRepository.Setup(r => r.GetRolesAsync(user))
                           .ReturnsAsync(expectedRoles);
        //Act
        var actual = await _cut.Handle(command, TestConstants.EmptyToken);
        
        //Assert
        Assert.Equivalent(expectedDto, actual);
    }
}
