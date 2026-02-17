using System.Collections.Frozen;
using FluentValidation;
using Restaurants.Application.Common.Models;

namespace Restaurants.Application.Common.Validators;

public class QueryParametersValidator : AbstractValidator<QueryParameters>
{
    private static readonly FrozenSet<int> _allowedPageSizes = 
        new[] { 5, 10, 15, 30 }.ToFrozenSet();

    public QueryParametersValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .LessThanOrEqualTo(ApplicationConstants.MaximumPage)
            .WithMessage($"Page number must be between {ApplicationConstants.DefaultPage} and {ApplicationConstants.MaximumPage}.");

        RuleFor(x => x.PageSize)
            .Must(size => _allowedPageSizes.Contains(size))
            .WithMessage($"Page size must be one of [{string.Join(", ", _allowedPageSizes)}]");
    }
}