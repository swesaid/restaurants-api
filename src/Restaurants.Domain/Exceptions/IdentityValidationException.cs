namespace Restaurants.Domain.Exceptions;

public sealed class IdentityValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public IdentityValidationException(IReadOnlyList<string> errors)
        :base("Identity validation failed.")
    {
        Errors = errors;
    }
    
    public IdentityValidationException(string message, IReadOnlyList<string> errors) 
        : base(message)
    {
        Errors = errors;
    }
}