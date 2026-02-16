using MediatR;
using Restaurants.Application.Restaurants.DTO;

namespace Restaurants.Application.Restaurants.Queries.GetRestaurantById;

public class GetRestaurantByIdQuery : IRequest<RestaurantDetailsDto>
{
    public int Id { get; set; }

    public GetRestaurantByIdQuery(int id)
    {
        Id = id;
    }
}