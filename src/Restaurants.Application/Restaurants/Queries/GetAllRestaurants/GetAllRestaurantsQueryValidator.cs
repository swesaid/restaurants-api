using FluentValidation;
using Restaurants.Application.Common.Validators;

namespace Restaurants.Application.Restaurants.Queries.GetAllRestaurants;

public class GetAllRestaurantsQueryValidator : AbstractValidator<GetAllRestaurantsQuery>
{
    public GetAllRestaurantsQueryValidator()
    {
        RuleFor(x => x.Parameters).SetValidator(new QueryParametersValidator());
    }
}