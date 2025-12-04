using System.Collections.Immutable;
using FluentValidation;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    private static readonly ImmutableHashSet<string> ValidCategories = ImmutableHashSet.Create
    (
        "Italian",
        "Mexican",
        "Japanese",
        "American",
        "Indian"
    );
    
    public UpdateRestaurantCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be positive.");
        
        RuleFor(command => command.Name)
            .Length(DomainConstants.RestaurantNameMinLength, DomainConstants.RestaurantNameMaxLength);
    }
}