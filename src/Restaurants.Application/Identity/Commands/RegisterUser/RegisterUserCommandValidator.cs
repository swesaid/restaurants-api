using FluentValidation;
using Restaurants.Application.Extensions;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Identity.Commands.RegisterUser;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100);

        RuleFor(x => x.FirstName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(1, 100)
            .Matches(@"^[\p{L}\s'-]+$")
            .WithMessage("{PropertyName} can only contain letters.");

        RuleFor(x => x.LastName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Length(1, 100)
            .Matches(@"^[\p{L}\s'-]+$")
            .WithMessage("{PropertyName} can only contain letters.");

        When(x => !string.IsNullOrWhiteSpace(x.Country), () =>
        {
            RuleFor(x => x.Country)
                .Must(country => Countries.All.Contains(country!))
                .WithMessage("The selected country is not supported.");
        });
        
        When(x => x.IsOwner, () =>
        {
            RuleFor(x => x.DateOfBirth)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Date of birth is required for account owners.")
                .Must(dob => dob.HasValue && dob.Value.IsWithinAgeRange(DomainConstants.UserMinAge, DomainConstants.UserMaxAge))
                .WithMessage($"You must be at least {DomainConstants.UserMinAge} years old to register as an owner.");
        });
    }
}