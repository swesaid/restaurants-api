using FluentValidation.Results;

namespace Restaurants.Domain.Exceptions;

public class EntityValidationException : Exception
{
    public EntityValidationException()
    {
        
    }
    
    public EntityValidationException(string message) : base(message)
    {
        
    }

    public EntityValidationException(string message, Exception inner) 
        : base(message, inner)
    {

    }
    
    public EntityValidationException(IEnumerable<ValidationFailure> validationErrors)
        : base(string.Join("\n", validationErrors))
    {

    }
}