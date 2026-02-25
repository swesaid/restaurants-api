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
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<IMapper> _mockMapper;

    public UpdateCurrentUserCommandHandlerTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockMapper = new Mock<IMapper>();
        var mockLogger = new Mock<ILogger<UpdateCurrentUserCommandHandler>>();
        
        _cut = new UpdateCurrentUserCommandHandler(_mockUserRepository.Object, _mockMapper.Object, mockLogger.Object);
    }
    
    [Fact]
    
    public async Task Handle_ForNonExistingUser_ThrowsUserNotFoundException()
    {
        //Arrange
        var command = new UpdateCurrentUserCommand { UserId = TestConstants.ValidId };
        
        _mockUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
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
        
        _mockUserRepository.Setup(r => r.GetByIdAsync(command.UserId))
                           .ReturnsAsync(user);

        _mockUserRepository.Setup(r => r.UpdateAsync(user))
                           .ReturnsAsync(result);
        
        _mockMapper.Setup(m => m.Map(command, user))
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