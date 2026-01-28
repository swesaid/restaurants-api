using MediatR;

namespace Restaurants.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommand : IRequest
{
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
}