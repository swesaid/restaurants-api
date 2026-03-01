using FluentValidation;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.UpdateRestaurant;

public class UpdateRestaurantCommandValidator : AbstractValidator<UpdateRestaurantCommand>
{
    public UpdateRestaurantCommandValidator(IRepository<Category> categoryRepository)
    {
        RuleFor(command => command.Id)
            .GreaterThan(0)
            .WithMessage("Id must be positive.");
        
        RuleFor(command => command.CategoryId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(async (id, cancellationToken) => 
            {
                bool exists = await categoryRepository.ExistsAsync(id, cancellationToken);
                return exists;
            })
            .WithMessage("The Category with id {PropertyValue} does not exist.");
        
        RuleFor(command => command.Name)
            .Length(DomainConstants.RestaurantNameMinLength, DomainConstants.RestaurantNameMaxLength)
            .WithMessage($"Restaurant name must be between {DomainConstants.RestaurantNameMinLength} and {DomainConstants.RestaurantNameMaxLength}");
    }
}