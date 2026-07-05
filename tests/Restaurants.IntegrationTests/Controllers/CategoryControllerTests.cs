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
            new Category() { Name = "Category 1", Slug = "category-1" },
            new Category() { Name = "Category 2", Slug = "category-2" },
            new Category() { Name = "Category 3", Slug = "category-3" },
        };

        await ExecuteDbContextAsync(async db =>
        {
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();
        });

        //Act
        var response = await Client.GetAsync("/api/categories");
        var categoryDtos = await response.Content.ReadFromJsonAsync<IEnumerable<CategoryDto>>();
        
        var actualCategories = categoryDtos?.Select(
            c => new Category
            {
                Id = c.Id, 
                Name = c.Name, 
                Slug = c.Slug
            }).ToList();
        
        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(categoryDtos);
        
        Assert.Equivalent(categories, actualCategories);
    }
}