namespace Restaurants.Domain.Exceptions;

public sealed class IdentityOperationException : IdentityException
{
    public IdentityOperationException(string message, IReadOnlyList<string> errors) 
        : base(message, errors)
    {
    }
}