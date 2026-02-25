using Restaurants.Application.Common.Models;

namespace Restaurants.Tests.Common.Models;

public class PagedResultTests
{
    [Theory]
    [InlineData(15, 5, 3)]
    [InlineData(12, 5, 3)]
    [InlineData(5, 5, 1)]
    [InlineData(1, 10, 1)]

    public void Constructor_WhenGivenTotalItemsAndPageSize_CalculatesTotalPagesCorrectly(int totalItemsCount, 
                                                                                         int pageSize, 
                                                                                         int expectedTotalPages)
    {
        //Arrange
        var items = Array.Empty<object>();
        int page = 1;

        //Act
        var pagedResult = new PagedResult<object>(items, page, pageSize, totalItemsCount);
        
        //Assert
        Assert.Equal(expectedTotalPages, pagedResult.TotalPages);
    }
}