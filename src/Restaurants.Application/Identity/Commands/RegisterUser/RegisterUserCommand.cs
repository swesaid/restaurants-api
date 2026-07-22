using MediatR;

namespace Restaurants.Application.Identity.Commands.RegisterUser;

public class RegisterUserCommand : IRequest
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public DateOnly? DateOfBirth { get; set; }
    public string? Country { get; set; }
    public bool IsOwner { get; set; } = false;
}