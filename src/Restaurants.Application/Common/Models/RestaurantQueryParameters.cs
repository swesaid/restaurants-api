namespace Restaurants.Application.Common.Models;

public class RestaurantQueryParameters : QueryParameters
{
    public HashSet<int> SelectedCategoryIds { get; set; } = new HashSet<int>();
    public bool? HasDelivery  { get; set; }
}