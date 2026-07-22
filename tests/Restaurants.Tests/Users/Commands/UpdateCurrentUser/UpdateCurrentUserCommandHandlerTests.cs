using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Users.Commands.UpdateCurrentUser;
using Restaurants.Domain.Common;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandHandlerTests
{
    private readonly UpdateCurrentUserCommandHandler _cut;
    private readonly Mock<IUserRepository> _stubUserRepository;
    private readonly Mock<IMapper> _stubMapper;

    public UpdateCurrentUserCommandHandlerTests()
    {
        _stubUserRepository = new Mock<IUserRepository>();
        _stubMapper = new Mock<IMapper>();
        var dummyLogger = new Mock<ILogger<UpdateCurrentUserCommandHandler>>();
        
        _cut = new UpdateCurrentUserCommandHandler(_stubUserRepository.Object, _stubMapper.Object, dummyLogger.Object);
    }
    
    [Fact]
    
    public async Task Handle_ForNonExistingUser_ThrowsUserNotFoundException()
    {
        //Arrange
        var command = new UpdateCurrentUserCommand { UserId = TestConstants.ValidId };
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(default(User));
        //Act, Assert
        await Assert.ThrowsAsync<UserNotFoundException>(async () =>
        {
            await _cut.Handle(command, TestConstants.EmptyToken);
        });
    }
    
    [Fact]

    public async Task Handle_ForUnsuccessfulUpdate_ThrowsIdentityValidationException()
    {
        //Arrange
        var command = new UpdateCurrentUserCommand { UserId = TestConstants.ValidId };
        var user = new User {Id = command.UserId};
        var errors = new[] { "Test Error" };
        var result = Result.Failure(errors);
        
        _stubUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(user);

        _stubUserRepository.Setup(r => r.UpdateAsync(user))
                           .ReturnsAsync(result);
        
        _stubMapper.Setup(m => m.Map(command, user))
                   .Returns(user);
        
        //Act, Assert
        var exception = await Assert.ThrowsAsync<IdentityValidationException>(async () =>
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