namespace Restaurants.Domain.Exceptions;

public abstract class IdentityException : Exception
{
    public IReadOnlyList<string>? Errors { get; }
    
    protected IdentityException(string message, IReadOnlyList<string>? errors = null) 
        : base(message)
    {
        Errors = errors;
    }
}