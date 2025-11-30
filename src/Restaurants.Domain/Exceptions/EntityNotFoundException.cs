namespace Restaurants.Domain.Exceptions;

public class EntityNotFoundException : Exception
{
    public EntityNotFoundException()
    {
        
    }
    
    public EntityNotFoundException(string message) : base(message)
    {
        
    }

    public EntityNotFoundException(string message, Exception inner) 
        : base(message, inner)
    {

    }

    public EntityNotFoundException(int id)
        : base($"No entity was found with id = {id}")
    {

    }
    
    public EntityNotFoundException(int id, Exception inner)
        : base($"No entity was found with id = {id}", inner)
    {

    }

    public EntityNotFoundException(string entityName, int id)
        : base($"No {entityName} was found with id = {id}")
    {

    }

    public EntityNotFoundException(string entityName, int id, Exception inner)
        : base($"No {entityName} was found with id = {id}", inner)
    {

    }
}