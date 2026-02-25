using Restaurants.Application.Common.Models;
using Restaurants.Application.Common.Validators;

namespace Restaurants.Tests.Common.Validators;

public class QueryParametersValidatorTests
{
    private readonly QueryParametersValidator _cut;

    public QueryParametersValidatorTests()
    {
        _cut = new QueryParametersValidator();
    }

    [Fact]

    public async Task ValidateAsync_ForValidPageAndPageSize_ReturnsTrue()
    {
        //Arrange
        var parameters = new QueryParameters
        {
            Page = 1,
            PageSize = 10,
        };
        
        //Act
        var result = await _cut.ValidateAsync(parameters);
        
        //Assert
        Assert.True(result.IsValid);
        Assert.True(result.Errors.Count == 0);
    }

    [Theory]
    [InlineData(0, 5)] //invalid page, valid pageSize
    [InlineData(5001, 10)] //invalid page, valid pageSize
    [InlineData(1, 3)] //valid page, invalid pageSize

    public async Task ValidateAsync_ForInvalidInput_ReturnsFalse(int page, int pageSize)
    {
        //Arrange
        var parameters = new QueryParameters
        {
            Page = page,
            PageSize = pageSize,
        };
        
        //Act
        var result = await _cut.ValidateAsync(parameters);
        
        //Assert
        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count > 0);
    }
}