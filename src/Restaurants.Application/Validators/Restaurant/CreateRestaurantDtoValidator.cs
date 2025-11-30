using System.Collections.Immutable;
using FluentValidation;
using Restaurants.Application.DTO;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Validators.Restaurant;

public class CreateRestaurantDtoValidator : AbstractValidator<CreateRestaurantDto>
{
    private static readonly ImmutableHashSet<string> ValidCategories = ImmutableHashSet.Create
    (
        "Italian",
        "Mexican",
        "Japanese",
        "American",
        "Indian"
    );
    
    public CreateRestaurantDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .Length(DomainConstants.RestaurantNameMinLength, DomainConstants.RestaurantNameMaxLength);

        RuleFor(dto => dto.Category)
            .Must(ValidCategories.Contains)
            .WithMessage("Invalid category. Please choose from the valid categories.");

        RuleFor(dto => dto.ContactEmail)
            .EmailAddress()
            .WithMessage("Please provide a valid email address");

        RuleFor(dto => dto.Address)
            .NotNull()
            .DependentRules(() =>
            {
                RuleFor(dto => dto.Address!.PostalCode)
                    .Matches(DomainConstants.PostalCodeRegex)
                    .WithMessage("Please provide a valid postal code (XX-XXX).");
            });

    }
}