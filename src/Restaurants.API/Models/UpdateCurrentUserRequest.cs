namespace Restaurants.API.Models;

public class UpdateCurrentUserRequest
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
}