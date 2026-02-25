using Restaurants.Application.Extensions;
using Restaurants.Domain.Constants;

namespace Restaurants.Tests.Extensions;

public class DateOnlyExtensionsTests
{
    [Fact]

    public void IsWithinAgeRange_ForMinimumAgeGreaterThanMaximumAge_ThrowsArgumentException()
    {
        //Arrange
        var date = DateOnly.FromDateTime(DateTime.UtcNow);
        
        //Act, Assert
        Assert.Throws<ArgumentException>(
            () => date.IsWithinAgeRange(DomainConstants.UserMaxAge, DomainConstants.UserMinAge));
    }

    [Fact]
    
    public void IsWithinAgeRange_ForTheFutureDateOfBirth_ReturnsFalse()
    {
        //Arrange
        var date = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(DomainConstants.UserMaxAge));

        //Act
        var result = date.IsWithinAgeRange(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public void IsWithinAgeRange_ForTheDateOfBirthLessThanMinimumAge_ReturnsFalse()
    {
        //Arrange
        var date = new DateOnly(2008, 12, 12);  //Age is 18 by year arithmetic, but it has not reached the 18

        //Act
        var result = date.IsWithinAgeRange(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        
        //Assert
        Assert.False(result);
    }
    
    [Fact]

    public void IsWithinAgeRange_ForTheDateOfBirthWithinAgeRange_ReturnsTrue()
    {
        //Arrange
        var date = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-DomainConstants.UserMinAge));

        //Act
        var result = date.IsWithinAgeRange(DomainConstants.UserMinAge, DomainConstants.UserMaxAge);
        
        //Assert
        Assert.True(result);
    }
}