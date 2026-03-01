using FluentValidation;
using Restaurants.Domain.Constants;
using Restaurants.Domain.Entities;
using Restaurants.Domain.Repositories;

namespace Restaurants.Application.Restaurants.Commands.CreateRestaurant;

public class CreateRestaurantCommandValidator : AbstractValidator<CreateRestaurantCommand>
{
    public CreateRestaurantCommandValidator(IRepository<Category> categoryRepository)
    {
        //TODO: Enforce better Name check for restaurants

        RuleFor(command => command.Name)
            .Length(DomainConstants.RestaurantNameMinLength, DomainConstants.RestaurantNameMaxLength)
            .WithMessage($"Restaurant name must be between {DomainConstants.RestaurantNameMinLength} and {DomainConstants.RestaurantNameMaxLength}");

        RuleFor(command => command.CategoryId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .MustAsync(async (id, cancellationToken) => 
            {
                bool exists = await categoryRepository.ExistsAsync(id, cancellationToken);
                return exists;
            })
            .WithMessage("The Category with id {PropertyValue} does not exist.");

        RuleFor(command => command.ContactEmail)
            .EmailAddress()
            .WithMessage("Please provide a valid email address");

        When(command => command.Address is not null, () =>
        {
           RuleFor(command => command.Address!.PostalCode)
                .Matches(DomainConstants.PostalCodeRegex)
                .WithMessage("Please provide a valid postal code.")
                .When(command => !string.IsNullOrWhiteSpace(command.Address!.PostalCode));
        });
    }
}