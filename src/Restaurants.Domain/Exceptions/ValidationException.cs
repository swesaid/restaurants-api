using FluentValidation.Results;

namespace Restaurants.Domain.Exceptions;

public sealed class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }
    private const string DefaultMessage = "One or more validation failures have occurred.";

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : base (DefaultMessage)
    {

        Errors = failures.GroupBy(x => x.PropertyName, x => x.ErrorMessage)
                         .ToDictionary(failureGroup => failureGroup.Key,
                                       failureGroup => failureGroup.ToArray());
    }

    public ValidationException(string propertyName, string errorMessage)
    {
        Errors = new Dictionary<string, string[]>
        {
            { propertyName, new[] {errorMessage} }
        };
    }
}