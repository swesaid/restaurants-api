namespace Restaurants.Domain.Exceptions;

public sealed class IdentityValidationException : IdentityException
{
    public IdentityValidationException(string message, IReadOnlyList<string> errors) 
        : base(message, errors)
    {
    }
}