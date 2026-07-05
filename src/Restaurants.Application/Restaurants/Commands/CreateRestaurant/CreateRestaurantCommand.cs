using MediatR;
using Restaurants.Application.Restaurants.DTO;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommand : IRequest<int>
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool HasDelivery  { get; set; }
    public string? ContactEmail { get; set; }
    public string ContactNumber { get; set; } = default!;
    public AddressDto Address { get; set; } = default!;
    
    public int CategoryId { get; set; }
    
    public int OwnerId { get; set; }
}