using FluentValidation;
using Restaurants.Domain;
using Restaurants.Domain.Constants;

namespace Restaurants.Application.Dishes.Commands.UpdateDishOfRestaurant;

public class UpdateDishOfRestaurantCommandValidator : AbstractValidator<UpdateDishOfRestaurantCommand>
{
    public UpdateDishOfRestaurantCommandValidator()
    {
        RuleFor(command => command.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price must be non-negative.");

        RuleFor(command => command.KiloCalories)
            .GreaterThan(0)
            .WithMessage("KiloCalories must be positive.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .Length(DomainConstants.DishNameMinLength, DomainConstants.DishNameMaxLength);

        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Dish ID must be valid.");
        
        RuleFor(command => command.RestaurantId)
            .GreaterThan(0)
            .WithMessage("Restaurant ID must be valid.");
    }
}