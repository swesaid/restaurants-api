using Restaurants.Application;
using Restaurants.Application.Common.Models;

namespace Restaurants.IntegrationTests.TestData.Builders.ModelBuilders.Restaurant;

internal class RestaurantQueryParametersBuilder
{
    private readonly RestaurantQueryParameters _parameters = new RestaurantQueryParameters()
    {
        Page = ApplicationConstants.DefaultPage,
        PageSize = ApplicationConstants.DefaultPageSize,
        SelectedCategoryIds = new HashSet<int>(),
    };

    internal RestaurantQueryParametersBuilder WithPage(int page)
    {
        _parameters.Page = page;
        return this;
    }

    internal RestaurantQueryParametersBuilder WithPageSize(int pageSize)
    {
        _parameters.PageSize = pageSize;
        return this;
    }

    internal RestaurantQueryParametersBuilder WithSearch(string search)
    {
        _parameters.Search = search;
        return this;
    }

    internal RestaurantQueryParametersBuilder WithSortBy(string sortBy)
    {
        _parameters.SortBy = sortBy;
        return this;
    }

    internal RestaurantQueryParametersBuilder WithSortOrder(string sortOrder)
    {
        _parameters.SortOrder = sortOrder;
        return this;
    }

    internal RestaurantQueryParametersBuilder WithHasDelivery(bool hasDelivery)
    {
        _parameters.HasDelivery = hasDelivery;
        return this;
    }

    internal RestaurantQueryParametersBuilder WithSelectedCategoryIds(params int[] selectedCategoryIds)
    {
        foreach (int categoryId in selectedCategoryIds)
        {
            _parameters.SelectedCategoryIds.Add(categoryId);
        }
        return this;
    }

    internal RestaurantQueryParameters Build() => _parameters;
}