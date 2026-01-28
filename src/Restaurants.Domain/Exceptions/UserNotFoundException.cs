using Restaurants.Domain.Entities;

namespace Restaurants.Domain.Exceptions;

public class UserNotFoundException : EntityNotFoundException
{
    public UserNotFoundException()
    {
        
    }

    public UserNotFoundException(string message) 
        : base(message)
    {
        
    }

    public UserNotFoundException(string message, Exception inner) 
        : base(message, inner)
    {

    }
    
    public UserNotFoundException(int id)
        : base(nameof(User), id)
    {
        
    }
    
    public UserNotFoundException(int id, Exception inner)
        : base(nameof(User), id, inner)
    {
        
    }
}