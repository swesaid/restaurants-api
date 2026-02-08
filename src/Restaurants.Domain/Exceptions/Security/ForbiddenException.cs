namespace Restaurants.Domain.Exceptions.Security;

public class ForbiddenException : Exception
{
    public ForbiddenException(string message)
        : base(message)
    {
    }
}