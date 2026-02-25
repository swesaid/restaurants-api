using MediatR;

namespace Restaurants.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommand : IRequest
{
    public int UserId { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
}