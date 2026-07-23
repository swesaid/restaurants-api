using AutoMapper;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Auth.Commands.RegisterUser;
using Restaurants.Domain.Common;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Exceptions;
using Restaurants.Domain.Repositories;

namespace Restaurants.Tests.Auth.Commands.RegisterUser;

public class RegisterUserCommandHandlerTests
{
    private readonly RegisterUserCommandHandler _cut;
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<IMapper> _stubMapper;

    public RegisterUserCommandHandlerTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _stubMapper = new Mock<IMapper>();
        var dummyLogger = new Mock<ILogger<RegisterUserCommandHandler>>();
        
        _cut = new RegisterUserCommandHandler(_mockUserRepository.Object, 
                                              _stubMapper.Object, 
                                              dummyLogger.Object);
    }

    [Fact]
    
    public async Task Handle_ForValidData_RegistersUserSuccessfully()
    {
        // Arrange
        var command = new RegisterUserCommand();
        var user = new User();
        
        _stubMapper.Setup(m => m.Map<User>(command))
                   .Returns(user);
        
        _mockUserRepository.Setup(r => r.RegisterAsync(user, It.IsAny<string>(), It.IsAny<bool>(), CancellationToken.None))
                           .ReturnsAsync(Result.Success);
        // Act
        await _cut.Handle(command, CancellationToken.None);

        // Assert
        _mockUserRepository.Verify(r => r.RegisterAsync(user, It.IsAny<string>(), It.IsAny<bool>(), CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_ForFailedRegistration_ThrowsIdentityOperationException()
    {
        // Arrange
        var command = new RegisterUserCommand();
        var user = new User();
        var errors = new[] { "Error1", "Error2" };
        var result = Result.Failure(errors);

        _stubMapper.Setup(m => m.Map<User>(command))
                   .Returns(user);
        
        _mockUserRepository.Setup(r => r.RegisterAsync(user, It.IsAny<string>(), It.IsAny<bool>(), CancellationToken.None))
                           .ReturnsAsync(result);

        // Act, Assert
        var exception = await Assert.ThrowsAsync<IdentityOperationException>(async () =>
        {
            await _cut.Handle(command, CancellationToken.None);
        });
        
        Assert.Multiple(() =>
        {
            Assert.NotNull(exception.Errors);
            Assert.Equal(errors.Length, exception.Errors.Count);
            Assert.All(errors, error => Assert.Contains(error, exception.Errors));
        });
    }
}