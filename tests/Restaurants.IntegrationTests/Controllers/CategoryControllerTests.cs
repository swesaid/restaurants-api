using System.Net;
using System.Net.Http.Json;
using Restaurants.Application.Categories.DTO;
using Restaurants.Domain.Entities;
using Restaurants.IntegrationTests.Configurations;

namespace Restaurants.IntegrationTests.Controllers;

public class CategoryControllerTests : IntegrationTestBase
{
    public CategoryControllerTests(CustomApiFactory factory) 
        : base(factory)
    {
    }

    [Fact]

    public async Task GetAllCategories_ForExistingCategories_ReturnsOk()
    {
        //Arrange
        var categories = new List<Category>
        {
            new Category() { Name = "Category 1" },
            new Category() { Name = "Category 2" },
            new Category() { Name = "Category 3" },
        };

        await ExecuteDbContextAsync(async db =>
        {
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();
        });

        //Act
        var response = await Client.GetAsync("/api/categories");
        var categoryDtos = await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>();
        
        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(categoryDtos);

        var expectedNames = categories.Select(c => c.Name).ToList();
        var actualNames = categoryDtos.Select(c => c.Name).ToList();

        Assert.Equivalent(expectedNames, actualNames);
    }
}