namespace Restaurants.API.Models.User;

public class UpdateCurrentUserRequest
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
}