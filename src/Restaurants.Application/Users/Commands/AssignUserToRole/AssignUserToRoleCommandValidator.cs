using FluentValidation;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommandValidator : AbstractValidator<AssignUserToRoleCommand>
{
    public AssignUserToRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Id must be positive.");

        RuleFor(x => x.Role)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(Roles.All.Contains)
            .WithMessage("Invalid role.");
    }
}