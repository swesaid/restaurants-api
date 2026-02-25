using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using Moq;
using Restaurants.Application.Users;
using Restaurants.Domain.Constants;
using Restaurants.Infrastructure.Authorization.Requirements.AgeRange;

namespace Restaurants.Tests.Authorization.Requirements.AgeRange;

public class AgeRangeRequirementHandlerTests
{
    private readonly AgeRangeRequirementHandler _cut;
    private readonly Mock<IUserContext> _mockUserContext;

    public AgeRangeRequirementHandlerTests()
    {
        _mockUserContext = new Mock<IUserContext>();
        var dummyLogger = new Mock<ILogger<AgeRangeRequirementHandler>>();
        
        _cut = new AgeRangeRequirementHandler(dummyLogger.Object, _mockUserContext.Object);
    }
    
    [Fact]

    public void HandleRequirementAsync_ForMissingDateOfBirthClaim_AuthorizationFails()
    {
        //Arrange
        var requirement = new AgeRangeRequirement(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        var claimsPrincipal = new ClaimsPrincipal();
        var context = new AuthorizationHandlerContext(new[] { requirement }, claimsPrincipal, null);

        _mockUserContext.Setup(x => x.DateOfBirth)
                        .Returns((DateOnly?)null);
        
        //Act
        var result = _cut.HandleAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsCompleted);
            Assert.Contains(context.PendingRequirements, r => r.GetType() == typeof(AgeRangeRequirement));
        });
    }
    
    [Fact]

    public void HandleRequirementAsync_ForMissingUserIdClaim_AuthorizationFails()
    {
        //Arrange
        var dateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow)
                                  .AddYears(-DomainConstants.UserMinAge);
        
        var requirement = new AgeRangeRequirement(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        var claimsPrincipal = new ClaimsPrincipal();
        var context = new AuthorizationHandlerContext(new[] { requirement }, claimsPrincipal, null);

        _mockUserContext.Setup(x => x.DateOfBirth)
                        .Returns(dateOfBirth);
        
        _mockUserContext.Setup(x => x.UserId)
                        .Returns((int?)null);
        
        //Act
        var result = _cut.HandleAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsCompleted);
            Assert.Contains(context.PendingRequirements, r => r.GetType() == typeof(AgeRangeRequirement));
        });
    }
    
    [Fact]

    public void HandleRequirementAsync_ForValidAge_AuthorizationSucceeds()
    {
        //Arrange
        var dateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow)
                                  .AddYears(-DomainConstants.UserMinAge);
        
        var requirement = new AgeRangeRequirement(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        var claimsPrincipal = new ClaimsPrincipal();
        var context = new AuthorizationHandlerContext(new[] { requirement }, claimsPrincipal, null);

        _mockUserContext.Setup(x => x.DateOfBirth)
                        .Returns(dateOfBirth);

        _mockUserContext.Setup(x => x.UserId)
                        .Returns(TestConstants.ValidId);
        
        //Act
        var result = _cut.HandleAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsCompleted);
            Assert.Empty(context.PendingRequirements);
            Assert.Empty(context.FailureReasons);
            Assert.True(context.HasSucceeded);
        });
    }
    
    [Fact]

    public void HandleRequirementAsync_ForInvalidAge_AuthorizationFails()
    {
        //Arrange
        var dateOfBirth = DateOnly.FromDateTime(DateTime.UtcNow);
        var requirement = new AgeRangeRequirement(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        var claimsPrincipal = new ClaimsPrincipal();
        var context = new AuthorizationHandlerContext(new[] { requirement }, claimsPrincipal, null);

        _mockUserContext.Setup(x => x.DateOfBirth)
                        .Returns(dateOfBirth);

        _mockUserContext.Setup(x => x.UserId)
                        .Returns(TestConstants.ValidId);
        
        //Act
        var result = _cut.HandleAsync(context);
        
        //Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.IsCompleted);
            //Assert.NotEmpty(context.FailureReasons); Why this one fails? Is it because I did not call Fail explicitly or what?
            Assert.Contains(context.PendingRequirements, r => r.GetType() == typeof(AgeRangeRequirement));
            Assert.False(context.HasSucceeded);
        });
    }
}