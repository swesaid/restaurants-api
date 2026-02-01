using System.Collections.Immutable;
using FluentValidation;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Users.Commands.AssignUserToRole;

public class AssignUserToRoleCommandValidator : AbstractValidator<AssignUserToRoleCommand>
{
    private static readonly ImmutableHashSet<string> Roles =
        ImmutableHashSet.Create(
            StringComparer.OrdinalIgnoreCase,
            DomainConstants.UserRole,
            DomainConstants.OwnerRole,
            DomainConstants.AdminRole
        );
    
    public AssignUserToRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0)
            .WithMessage("Id must be positive.");

        RuleFor(x => x.Role)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(Roles.Contains)
            .WithMessage("Invalid role.");
    }
}