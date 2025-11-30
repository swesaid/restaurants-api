using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Exceptions;

public class RestaurantNotFoundException : EntityNotFoundException
{
    public RestaurantNotFoundException()
    {
        
    }

    public RestaurantNotFoundException(string message) 
        : base(message)
    {
        
    }

    public RestaurantNotFoundException(string message, Exception inner) 
        : base(message, inner)
    {

    }
    
    public RestaurantNotFoundException(int id)
        : base(nameof(Restaurant), id)
    {
        
    }
    
    public RestaurantNotFoundException(int id, Exception inner)
        : base(nameof(Restaurant), id, inner)
    {
        
    }
}