using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Moq;
using Restaurants.API.Contexts;
using Restaurants.Domain.Constants;
using Restaurants.Infrastructure.Constants;

namespace Restaurants.Tests.Contexts;

public class UserContextTests
{
    private readonly UserContext _cut;
    private readonly Mock<IHttpContextAccessor> _stubHttpContextAccessor;

    public UserContextTests()
    {
        _stubHttpContextAccessor = new Mock<IHttpContextAccessor>();
        _cut = new UserContext(_stubHttpContextAccessor.Object);
    }
    
    [Fact]

    public void UserId_ForMissingClaim_ReturnsNull()
    {
        //Arrange
        var claims = Array.Empty<Claim>();
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.UserId;

        // Assert
        Assert.Null(result);
    }

    [Fact]

    public void UserId_ForClaimValueThatIsNotAnInteger_ReturnsNull()
    {
        //Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "int-123")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.UserId;

        // Assert
        Assert.Null(result);
    }
    
    [Fact]

    public void UserId_ForExistingValidClaim_ReturnsUserIdAsInteger()
    {
        //Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, TestConstants.ValidId.ToString())
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.UserId;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.HasValue);
            Assert.Equal(TestConstants.ValidId, result.Value);
        });
    }

    [Fact]
    
    public void UserEmail_ForMissingClaim_ReturnsNull()
    {
        //Arrange
        var claims = Array.Empty<Claim>();
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.UserEmail;

        // Assert
        Assert.Null(result);
    }
    
    [Fact]

    public void UserEmail_ForExistingValidClaim_ReturnsItsValue()
    {
        //Arrange
        const string testEmail = "abc@def.ghi";
        
        var claims = new[]
        {
            new Claim(ClaimTypes.Email, testEmail)
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.UserEmail;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.False(string.IsNullOrWhiteSpace(result));
            Assert.Equal(testEmail, result);
        });
    }

    [Fact]

    public void IsAuthenticated_ForAuthenticatedUser_ReturnsTrue()
    {
        //Arrange
        var claimsIdentity = new ClaimsIdentity(new Claim[]{}, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
        
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        //Act
        var result = _cut.IsAuthenticated;
        
        //Assert
        Assert.True(result);
    }
    
    [Fact]

    public void IsAuthenticated_ForUnauthenticatedUser_ReturnsFalse()
    {
        //Arrange
        var claimsIdentity = new ClaimsIdentity(new Claim[]{});
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
        
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        //Act
        var result = _cut.IsAuthenticated;
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public void DateOfBirth_ForMissingClaim_ReturnsNull()
    {
        //Arrange
        var claims = Array.Empty<Claim>();
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.DateOfBirth;

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    
    public void DateOfBirth_ForClaimValueThatIsNotInValidFormat_ReturnsNull()
    {
        //Arrange
        var claims = new[]
        {
            new Claim(AppClaimTypes.DateOfBirth, "12/31/1970")
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.DateOfBirth;

        // Assert
        Assert.Null(result);
    }
    
    [Fact]
    
    public void DateOfBirth_ForExistingValidClaim_ReturnsItsValue()
    {
        //Arrange
        var dateOfBirth = new DateOnly(1970, 12, 31);
        var claims = new[]
        {
            new Claim(AppClaimTypes.DateOfBirth, dateOfBirth.ToString(AppClaimTypes.DateOfBirthFormat))
        };
        
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
       
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        // Act
        var result = _cut.DateOfBirth;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.True(result.HasValue);
            Assert.Equal(dateOfBirth, result.Value);
        });
    }

    [Fact]

    public void IsInRole_ForUserInTheSpecifiedRole_ReturnsTrue()
    {
        //Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.Role, Roles.User),
            new Claim(ClaimTypes.Role, Roles.Owner)
        };
        
        var claimsIdentity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
        
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        //Act
        var result = _cut.IsInRole(Roles.Owner);

        //Assert
        Assert.True(result);
    }
    
    [Fact]

    public void IsInRole_ForUserWhoIsNotInTheSpecifiedRole_ReturnsFalse()
    {
        //Arrange
        var claims = new[]
        {
            new Claim(ClaimTypes.Role, Roles.User),
            new Claim(ClaimTypes.Role, Roles.Owner)
        };
        
        var claimsIdentity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
        
        var httpContext = new DefaultHttpContext { User = claimsPrincipal };
        
        _stubHttpContextAccessor.Setup(x => x.HttpContext)
                                .Returns(httpContext);
        //Act
        var result = _cut.IsInRole(Roles.Admin);

        //Assert
        Assert.False(result);
    }
}