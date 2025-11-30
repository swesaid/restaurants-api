using FluentValidation.Results;

namespace Restaurants.Domain.Exceptions;

public class RestaurantValidationException : EntityValidationException
{
    public RestaurantValidationException()
    {
        
    }
    
    public RestaurantValidationException(string message) 
        : base(message) 
    {
        
    }
    
    public RestaurantValidationException(string message, Exception inner) 
        : base(message, inner ) 
    {
        
    }
    
    public RestaurantValidationException(IEnumerable<ValidationFailure> validationErrors) 
        : base(validationErrors) 
    {
        
    }
}