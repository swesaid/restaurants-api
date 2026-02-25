using FluentValidation;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandValidator : AbstractValidator<UpdateCurrentUserCommand>
{
    public UpdateCurrentUserCommandValidator()
    {
        RuleFor(command => command.UserId)
            .GreaterThanOrEqualTo(1);
        
        RuleFor(command => command.DateOfBirth)
            .Must(date => date!.Value.IsWithinAgeRange(DomainConstants.UserMinAge, DomainConstants.UserMaxAge))
            .WithMessage($"You must be at least {DomainConstants.UserMinAge} years old and not older than {DomainConstants.UserMaxAge}.")
            .When(command => command.DateOfBirth.HasValue);

        RuleFor(command => command.Country)
            .Must(Countries.All.Contains!)
            .WithMessage("The country you provided is not valid.")
            .When(command => !string.IsNullOrWhiteSpace(command.Country));
    }
}