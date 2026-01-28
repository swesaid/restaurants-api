using System.Collections.Immutable;
using FluentValidation;
using Restaurants.Domain;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
{
    private static readonly ImmutableHashSet<string> ValidCategories = ImmutableHashSet.Create
    (
        "Italian",
        "Mexican",
        "Japanese",
        "Thai",
        "Vietnamese",
        "Chinese",
        "Indian",
        "French",
        "Turkish",
        "Slavic",
        "Casual"
    );
    
    public CreateRestaurantCommandValidator()
    {
        RuleFor(command => command.Name)
            .Length(DomainConstants.RestaurantNameMinLength, DomainConstants.RestaurantNameMaxLength);

        RuleFor(command => command.Category)
            .Must(ValidCategories.Contains)
            .WithMessage("Invalid category. Please choose from the valid categories.");

        RuleFor(command => command.ContactEmail)
            .EmailAddress()
            .WithMessage("Please provide a valid email address");

        RuleFor(command => command.Address)
            .NotNull()
            .DependentRules(() =>
            {
                RuleFor(command => command.Address!.PostalCode)
                    .Matches(DomainConstants.PostalCodeRegex)
                    .WithMessage("Please provide a valid postal code (XX-XXX).");
            });

    }
}