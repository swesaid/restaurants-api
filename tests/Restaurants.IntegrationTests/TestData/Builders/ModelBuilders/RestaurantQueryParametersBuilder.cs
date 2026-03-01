using Restaurants.Application;
using Restaurants.Application.Common.Models;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders;

public class RestaurantQueryParametersBuilder
{
    private readonly RestaurantQueryParameters _parameters = new RestaurantQueryParameters()
    {
        Page = ApplicationConstants.DefaultPage,
        PageSize = ApplicationConstants.DefaultPageSize,
        SelectedCategoryIds = new HashSet<int>(),
    };

    public RestaurantQueryParametersBuilder WithPage(int page)
    {
        _parameters.Page = page;
        return this;
    }

    public RestaurantQueryParametersBuilder WithPageSize(int pageSize)
    {
        _parameters.PageSize = pageSize;
        return this;
    }

    public RestaurantQueryParametersBuilder WithSearch(string search)
    {
        _parameters.Search = search;
        return this;
    }

    public RestaurantQueryParametersBuilder WithSortBy(string sortBy)
    {
        _parameters.SortBy = sortBy;
        return this;
    }

    public RestaurantQueryParametersBuilder WithSortOrder(string sortOrder)
    {
        _parameters.SortOrder = sortOrder;
        return this;
    }

    public RestaurantQueryParametersBuilder WithHasDelivery(bool hasDelivery)
    {
        _parameters.HasDelivery = hasDelivery;
        return this;
    }

    public RestaurantQueryParametersBuilder WithSelectedCategoryIds(params int[] selectedCategoryIds)
    {
        foreach (int categoryId in selectedCategoryIds)
        {
            _parameters.SelectedCategoryIds.Add(categoryId);
        }
        return this;
    }

    public RestaurantQueryParameters Build() => _parameters;
}