using FluentValidation;
using Restaurants.Application.Common.Validators;

namespace Restaurants.Application.Dishes.Queries.GetAllDishesOfRestaurant;

public class GetAllDishesOfRestaurantQueryValidator : AbstractValidator<GetAllDishesOfRestaurantQuery>
{
    public GetAllDishesOfRestaurantQueryValidator()
    {
        RuleFor(x => x.RestaurantId)
            .GreaterThanOrEqualTo(1);
        
        RuleFor(x => x.Parameters)
            .SetValidator(new QueryParametersValidator());
    }
}