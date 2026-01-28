namespace Restaurants.Domain.Common;

public class Result
{
    public bool Succeeded { get; }
    public IReadOnlyList<Error> Errors { get; }

    protected Result(bool succeeded, IReadOnlyList<Error>? errors = null)
    {
        Errors = errors ?? Array.Empty<Error>();

        if (succeeded && Errors.Any())
        {
            throw new InvalidOperationException("Successful result cannot have errors.");
        }

        if (!succeeded && !Errors.Any())
        {
            throw new InvalidOperationException("Failed result must have errors.");
        }
        
        Succeeded = succeeded;
    }

    public static Result Success() => new(true);

    public static Result Failure(IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        
        return new Result(false, errors.ToArray());
    }
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool succeeded, T? value, IReadOnlyList<Error>? errors = null)
        : base(succeeded, errors)
    {
        if (succeeded && value is null)
        {
            throw new InvalidOperationException("Successful result must have a value.");
        }

        if (!succeeded && value is not null)
        {
            throw new InvalidOperationException("Failed result cannot have a value.");
        }
        
        Value = value;
    }

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        
        return new Result<T>(true, value);
    }

    public new static Result<T> Failure(IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        
        return new Result<T> (false, default, errors.ToArray());
    }
}