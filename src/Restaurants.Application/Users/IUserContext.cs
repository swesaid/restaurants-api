namespace Restaurants.Application.Users;

public interface IUserContext
{
    int? UserId { get; }
    string? UserEmail { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
    DateOnly? DateOfBirth { get; }
}