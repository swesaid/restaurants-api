using FluentValidation;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandValidator : AbstractValidator<UpdateCurrentUserCommand>
{
    public UpdateCurrentUserCommandValidator()
    {
        RuleFor(command => command.DateOfBirth)
            .Must(date => BeAtValidAge(date.Value))
            .WithMessage($"You must be at least {ApplicationConstants.UserMinAge} years old and not older than {ApplicationConstants.UserMaxAge}.")
            .When(command => command.DateOfBirth.HasValue);
        
        RuleFor(command => command.Country)
            .Must(Countries.Contains)
            .WithMessage("The country you provided is not valid.")
            .When(command => !string.IsNullOrWhiteSpace(command.Country));
    }

    private static bool BeAtValidAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (dateOfBirth > today)
        {
            return false;
        }
        
        int age = today.Year - dateOfBirth.Year;

        if (dateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        return age is >= ApplicationConstants.UserMinAge and <= ApplicationConstants.UserMaxAge;
    }
}