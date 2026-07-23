using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurants.Application.Common.Models;
using Restaurants.Application.Restaurants.DTO;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.IntegrationTests.Configurations;
using Restaurants.IntegrationTests.TestData.Builders.EntityBuilders;
using Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;
using Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Restaurant;

namespace Restaurants.IntegrationTests.Controllers;

public class RestaurantControllerTests : IntegrationTestBase
{
    private const string RequestUri = "api/restaurants";
    
    public RestaurantControllerTests(CustomApiFactory factory) 
        : base(factory)
    {
        
    }

    [Fact]

    public async Task GetRestaurantDetails_ForExistingRestaurant_ReturnsOk()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().Build();

        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .WithDishes(2)
            .Build();

        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}/{restaurant.Id}");
        
        //Assert
        Assert.True(response.IsSuccessStatusCode);
        var dto = await response.Content.ReadFromJsonAsync<RestaurantDetailsDto>();

        Assert.Multiple(() =>
        {
            Assert.NotNull(dto);
            Assert.Equal(restaurant.Id, dto.Id);
            Assert.Equal(restaurant.Name, dto.Name);
            Assert.Equal(restaurant.Description, dto.Description);
            Assert.Equal(category.Name, dto.Category);
            Assert.Equal(restaurant.HasDelivery, dto.HasDelivery);
            Assert.Equal(restaurant.Dishes.Count, dto.DishesCount);
        });
    }

    [Fact]

    public async Task GetRestaurantDetails_ForNonExistingRestaurant_ReturnsNotFound()
    {
        //Arrange, Act
        var response = await Client.GetAsync($"{RequestUri}/{TestConstants.ValidId}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }

    [Fact]

    public async Task CreateRestaurant_ForNotAuthenticatedUser_ReturnsUnauthorized()
    {
        //Arrange
        var request = new CreateRestaurantRequestBuilder().Build();
        
        //Act
        var response = await Client.PostAsJsonAsync(RequestUri, request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]

    public async Task CreateRestaurant_ForRegularUsers_ReturnsForbidden()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.User);
        
        var request = new CreateRestaurantRequestBuilder().Build();
        
        //Act
        var response = await Client.PostAsJsonAsync(RequestUri, request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]

    public async Task CreateRestaurant_ForInvalidInput_ReturnsBadRequest()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);
        
        var request = new CreateRestaurantRequestBuilder()
            .WithName(string.Empty)
            .Build();
        
        var expectedErrors = new Dictionary<string, string[]>
        {
            ["Name"] = new[] { $"Restaurant name must be between {DomainConstants.RestaurantNameMinLength} and {DomainConstants.RestaurantNameMaxLength}" },
            ["CategoryId"] = new[] { $"The Category with id {request.CategoryId} does not exist." },
        };
        
        //Act
        var response = await Client.PostAsJsonAsync(RequestUri, request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;

        var actualErrors = errorsElement.Deserialize<Dictionary<string, string[]>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
            Assert.Equivalent(expectedErrors, actualErrors);
        });
    }

    [Fact]

    public async Task CreateRestaurant_ForOwnerNotAtLegalAge_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().WithDateOfBirth(TestConstants.InvalidDateOfBirth).Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Categories.Add(category);
            db.Users.Add(user);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.Owner);
        
        var request = new CreateRestaurantRequestBuilder().WithCategoryId(category.Id).Build();
        
        //Act
        var response = await Client.PostAsJsonAsync(RequestUri, request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
        
    }

    [Fact]

    public async Task CreateRestaurant_ForValidInput_ReturnsCreated()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Categories.Add(category);
            db.Users.Add(user);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.Owner);
        
        var request = new CreateRestaurantRequestBuilder()
            .WithCategoryId(category.Id)
            .Build();
        
        //Act
        var response = await Client.PostAsJsonAsync(RequestUri, request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var locationUri = response.Headers.Location;
        Assert.NotNull(locationUri);
        
        int id = int.Parse(locationUri.Segments[^1]);
        Assert.StartsWith($"/{RequestUri}/{id}", locationUri.AbsolutePath);
        
        await ExecuteDbContextAsync(async db =>
        {
            var dto = await db.Restaurants.FindAsync(id);
            
            Assert.Multiple(() =>
            {
                Assert.NotNull(dto);
                Assert.Equal(category.Id, dto.CategoryId);
                Assert.Equal(request.Name, dto.Name);
                Assert.Equal(request.Description, dto.Description);
                Assert.Equal(user.Id, dto.OwnerId);
            });
        });
    }
    
    [Fact]

    public async Task UpdateRestaurant_ForNotAuthenticatedUser_ReturnsUnauthorized()
    {
        //Arrange
        var request = new UpdateRestaurantRequestBuilder().Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]

    public async Task UpdateRestaurant_ForRegularUsers_ReturnsForbidden()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.User);
        
        var request = new UpdateRestaurantRequestBuilder().Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    
    
    [Fact]

    public async Task UpdateRestaurant_ForInvalidInput_ReturnsBadRequest()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);
        
        var request = new UpdateRestaurantRequestBuilder()
            .WithName(string.Empty)
            .Build();
        
        var expectedErrors = new Dictionary<string, string[]>
        {
            ["Name"] = new[] { $"Restaurant name must be between {DomainConstants.RestaurantNameMinLength} and {DomainConstants.RestaurantNameMaxLength}" },
            ["CategoryId"] = new[] { $"The Category with id {request.CategoryId} does not exist." },
        };
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        var errorsElement = (JsonElement)problemDetails.Extensions["errors"]!;

        var actualErrors = errorsElement.Deserialize<Dictionary<string, string[]>>(
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Validation Failed", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("One or more validation failures have occurred.", problemDetails.Detail);
            Assert.Equivalent(expectedErrors, actualErrors);
        });
    }

    [Fact]

    public async Task UpdateRestaurant_ForNonExistingRestaurant_ReturnsNotFound()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Categories.Add(category);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);

        var request = new UpdateRestaurantRequestBuilder()
            .WithCategoryId(category.Id)
            .Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{TestConstants.ValidId}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }

    [Fact]

    public async Task UpdateRestaurant_ForUserWhoIsNotTheOwnerOfRestaurant_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .WithDishes(2)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id + 1, Roles.Owner);
        
        var request = new UpdateRestaurantRequestBuilder()
            .WithCategoryId(category.Id)
            .Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{restaurant.Id}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }
    
    [Fact]

    public async Task UpdateRestaurant_ForOwnerNotAtLegalAge_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().WithDateOfBirth(TestConstants.InvalidDateOfBirth).Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.Owner);
        
        var request = new UpdateRestaurantRequestBuilder().WithCategoryId(category.Id).Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{restaurant.Id}", request);
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }

    [Fact]

    public async Task UpdateRestaurant_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.Owner);
        
        var request = new UpdateRestaurantRequestBuilder()
            .WithCategoryId(category.Id)
            .Build();
        
        //Act
        var response = await Client.PatchAsJsonAsync($"{RequestUri}/{restaurant.Id}", request);
        
        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        await ExecuteDbContextAsync(async db =>
        {
            var updatedRestaurant = await db.Restaurants.FindAsync(restaurant.Id);
            
            Assert.Multiple(() =>
            {
                Assert.NotNull(updatedRestaurant);
                Assert.Equal(request.Name, updatedRestaurant.Name);
                Assert.Equal(request.CategoryId, updatedRestaurant.CategoryId);
                Assert.Equal(request.Description, updatedRestaurant.Description);
                Assert.Equal(request.HasDelivery, updatedRestaurant.HasDelivery);
            });
        });
    }
    
    [Fact]

    public async Task DeleteRestaurant_ForNotAuthenticatedUser_ReturnsUnauthorized()
    {
        //Arrange, Act
        var response = await Client.DeleteAsync($"{RequestUri}/{TestConstants.ValidId}");
        
        //Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Fact]
    
    public async Task DeleteRestaurant_ForRegularUsers_ReturnsForbidden()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.User);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{TestConstants.ValidId}");
        
        //Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    
    [Fact]
    
    public async Task DeleteRestaurant_ForInvalidRestaurantId_ReturnsBadRequest()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{-TestConstants.ValidId}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
            Assert.Equal("Invalid Input", problemDetails.Title);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
        });
    }
    
    [Fact]
    
    public async Task DeleteRestaurant_ForNonExistingRestaurant_ReturnsNotFound()
    {
        //Arrange
        AuthenticateAsUser(TestConstants.ValidId, Roles.Owner);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{TestConstants.ValidId}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
            Assert.Equal("Not Found", problemDetails.Title);
            Assert.Equal(StatusCodes.Status404NotFound, problemDetails.Status);
        });
    }
    
    [Fact]
    
    public async Task DeleteRestaurant_ForUserWhoIsNotTheOwnerOfRestaurant_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id + 1, Roles.Owner);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{restaurant.Id}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }
    
    [Fact]

    public async Task DeleteRestaurant_ForOwnerNotAtLegalAge_ReturnsForbidden()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().WithDateOfBirth(TestConstants.InvalidDateOfBirth).Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.Owner);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{restaurant.Id}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        
        //Assert
        Assert.NotNull(problemDetails);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.StartsWith(TestConstants.JsonProblemContentType, response.Content.Headers.ContentType?.ToString());
        });
        
        Assert.Multiple(() =>
        {
            Assert.Equal("Forbidden", problemDetails.Title);
            Assert.Equal(StatusCodes.Status403Forbidden, problemDetails.Status);
        });
    }
    
    [Fact]
    
    public async Task DeleteRestaurant_ForValidInput_ReturnsNoContent()
    {
        //Arrange
        var category = new CategoryBuilder().Build();
        var user = new UserBuilder().Build();
        var restaurant = new RestaurantBuilder()
            .WithCategory(category)
            .WithOwner(user)
            .Build();
        
        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.Add(restaurant);
            await db.SaveChangesAsync();
        });
        
        AuthenticateAsUser(user.Id, Roles.Admin);
        
        //Act
        var response = await Client.DeleteAsync($"{RequestUri}/{restaurant.Id}");
        
        //Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        await ExecuteDbContextAsync(async db =>
        {
            bool exists = await db.Restaurants.AnyAsync(q => q.Id == restaurant.Id);
            Assert.False(exists);
        });
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(0, 0)]

    public async Task GetAllRestaurants_ForInvalidPaginationValues_ReturnsBadRequest(int page, int pageSize)
    {
         //Arrange, Act
        var response = await Client.GetAsync($"{RequestUri}?Page={page}&PageSize={pageSize}");
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
    
        // Assert
        Assert.NotNull(problemDetails);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(StatusCodes.Status400BadRequest, problemDetails.Status);
            Assert.Equal("Validation Failed", problemDetails.Title);
        });
    }

    [Fact]

    public async Task GetAllRestaurants_ForValidPaginationValues_ReturnsOk()
    {
        //Arrange
        await SeedRestaurantsForQueriesAsync();
        const int page = 2, pageSize = 5;
        var expectedRestaurantNames = new List<string>{"Sultan's Kitchen", "Salamanca House", "Turkish Breeze"};
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}?Page={page}&PageSize={pageSize}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<RestaurantDto>>();
        
        //Assert
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(page, pagedResult.Page);
            Assert.Equal(pageSize, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(8, pagedResult.TotalItemsCount);
            Assert.Equal(3, pagedResult.Items.Count);
        });
        
        var returnedNames = GetRestaurantNames(pagedResult.Items);

        Assert.Equivalent(expectedRestaurantNames, returnedNames);
    }
    
    [Fact]

    public async Task GetAllRestaurants_WithoutPaginationParameters_AppliesDefaultPagination()
    {
        //Arrange
        await SeedRestaurantsForQueriesAsync();
        var expectedRestaurantNames = new List<string>{ "McDonald's", "Chili Steakhouse", "KFC", "Istanbul Modern", "Subway" };
        
        //Act
        var response = await Client.GetAsync(RequestUri);
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<RestaurantDto>>();
        
        //Assert
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(5, pagedResult.Items.Count);
            Assert.Equal(8, pagedResult.TotalItemsCount);
        });
        
        var returnedNames = GetRestaurantNames(pagedResult.Items);

        Assert.Equivalent(expectedRestaurantNames, returnedNames);
    }

    [Fact]

    public async Task GetAllRestaurants_ForSubmittedSearchTerm_ReturnsRestaurantNamesContainingSearchTerm()
    {
        //Arrange
        await SeedRestaurantsForQueriesAsync();
        const string searchTerm = "m";
        var expectedNames = new List<string> { "McDonald's", "Salamanca House", "Istanbul Modern" };

        //Act
        var response = await Client.GetAsync($"{RequestUri}?Search={searchTerm}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<RestaurantDto>>();

        //Assert
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(1, pagedResult.TotalPages);
            Assert.Equal(3, pagedResult.Items.Count);
        });

        var returnedNames = GetRestaurantNames(pagedResult.Items);

        Assert.Equivalent(expectedNames, returnedNames);
    }

    [Fact]

    public async Task GetAllRestaurants_ForValidSortParameters_ReturnsSortedRestaurants()
    {
        //Arrange
        await SeedRestaurantsForQueriesAsync();
        
        string sortBy = "category", sortOrder = "asc";
        
        var expected = new List<string> { "Fast Food", "Fast Food", "Fast Food", "Mexican", "Mexican", };
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}?SortBy={sortBy}&SortOrder={sortOrder}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<RestaurantDto>>();
        
        //Assert
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(5, pagedResult.Items.Count);
        });

        for (int i = 0; i < pagedResult.Items.Count; i++)
        {
            string actual = pagedResult.Items[i].Category;
            Assert.Equal(expected[i], actual);
        }
    }

    [Fact]

    public async Task GetAllRestaurants_ForSelectedCategoryIds_FiltersRestaurantsByCategory()
    {
        //Arrange
        await SeedRestaurantsForQueriesAsync();

        var categories = new List<Category>();
        var expectedCategories = new List<string> { "Fast Food", "Turkish" };

        await ExecuteDbContextAsync(async db =>
        {
            categories = await db.Categories.Where(c => c.Name != "Mexican")
                                            .ToListAsync();
        });

        var firstCategory = categories.Select(c => c.Id).First();
        var lastCategory = categories.Select(c => c.Id).Last();
        
        var filterQuery = $"SelectedCategoryIds={firstCategory}&SelectedCategoryIds={lastCategory}";
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}?{filterQuery}");
        
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<RestaurantDto>>();
        
        //Assert
        Assert.NotNull(pagedResult);
        
        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(5, pagedResult.PageSize);
            Assert.Equal(2, pagedResult.TotalPages);
            Assert.Equal(5, pagedResult.Items.Count);
            Assert.Equal(6, pagedResult.TotalItemsCount);
        });
        
        var actualCategories = pagedResult.Items.Select(c => c.Category)
                                                .ToList();

        Assert.All(actualCategories, category => Assert.Contains(category, expectedCategories));
    }

    [Fact]

    public async Task GetAllRestaurants_ForAllQueryParameters_ReturnsRestaurantsCorrectly()
    {
        //Arrange
        await SeedRestaurantsForQueriesAsync();
        
        var categories = new List<Category>();
        
        await ExecuteDbContextAsync(async db =>
        {
            categories = await db.Categories.Where(c => c.Name != "Fast Food")
                                            .ToListAsync();
        });

        var firstCategory = categories.Select(c => c.Id).First();
        var lastCategory = categories.Select(c => c.Id).Last();
        
        var filterQuery = $"SelectedCategoryIds={firstCategory}&SelectedCategoryIds={lastCategory}&HasDelivery=true";
        var paginationQuery = "Page=1&PageSize=10";
        var searchQuery = "Search=c";
        var sortQuery = "SortBy=name&SortOrder=desc";
        
        //Act
        var response = await Client.GetAsync($"{RequestUri}?{filterQuery}&{paginationQuery}&{searchQuery}&{sortQuery}");
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<RestaurantDto>>();

        //Assert
        Assert.NotNull(pagedResult);

        Assert.Multiple(() =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(1, pagedResult.Page);
            Assert.Equal(10, pagedResult.PageSize);
            Assert.Equal(1, pagedResult.TotalPages);
            Assert.Equal(2, pagedResult.Items.Count);
            Assert.Equal(2, pagedResult.TotalItemsCount);
        });
        
        var restaurantNames = GetRestaurantNames(pagedResult.Items);
        
        Assert.Equal("Sultan's Kitchen", restaurantNames[0]);
        Assert.Equal("Salamanca House", restaurantNames[^1]);
    }

    private async Task SeedRestaurantsForQueriesAsync()
    {
        //Categories
        var category1 = new CategoryBuilder().WithName("Fast Food").Build();
        var category2 = new CategoryBuilder().WithName("Mexican").Build();
        var category3 = new CategoryBuilder().WithName("Turkish").Build();
        
        //Users
        var user1 = new UserBuilder().WithEmail("user1@test.com").Build();
        var user2 = new UserBuilder().WithEmail("user2@test.com").Build();
        var user3 = new UserBuilder().WithEmail("user3@test.com").Build();

        //Restaurants
        var restaurants = new List<Restaurant>
        {
            new RestaurantBuilder().WithName("McDonald's").WithCategory(category1).WithOwner(user1).WithDelivery(true).Build(),
            new RestaurantBuilder().WithName("Chili Steakhouse").WithCategory(category2).WithOwner(user2).WithDelivery(false).Build(),
            new RestaurantBuilder().WithName("KFC").WithCategory(category1).WithOwner(user1).WithDelivery(true).Build(),
            new RestaurantBuilder().WithName("Istanbul Modern").WithCategory(category3).WithOwner(user3).WithDelivery(true).Build(),
            new RestaurantBuilder().WithName("Subway").WithCategory(category1).WithOwner(user1).WithDelivery(true).Build(),
            new RestaurantBuilder().WithName("Sultan's Kitchen").WithCategory(category3).WithOwner(user3).WithDelivery(true).Build(),
            new RestaurantBuilder().WithName("Salamanca House").WithCategory(category2).WithOwner(user2).WithDelivery(true).Build(),
            new RestaurantBuilder().WithName("Turkish Breeze").WithCategory(category3).WithOwner(user3).WithDelivery(true).Build(),
        };

        await ExecuteDbContextAsync(async db =>
        {
            db.Restaurants.AddRange(restaurants);
            await db.SaveChangesAsync();
        });
    }

    private static IReadOnlyList<string> GetRestaurantNames(IReadOnlyList<RestaurantDto> restaurants)
    {
        return restaurants.Select(r => r.Name)
                          .ToList();
    }
}