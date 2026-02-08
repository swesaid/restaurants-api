namespace Restaurants.Domain.Exceptions.Security;

public class UnauthenticatedException : Exception
{
    public UnauthenticatedException() 
        : base("User is not authenticated.")
    {
    }

    public UnauthenticatedException(string message)
        : base(message)
    {
    }
}