using System.Text.Json.Serialization;
using MediatR;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }   
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool HasDelivery { get; set; }
    
    public int CategoryId { get; set; }
}