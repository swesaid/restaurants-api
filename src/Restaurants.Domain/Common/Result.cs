namespace Restaurants.Domain.Common;

public class Result
{
    public bool Succeeded { get; }
    public IReadOnlyList<string> Errors { get; }

    protected Result(bool succeeded, IReadOnlyList<string>? errors = null)
    {
        Errors = errors ?? Array.Empty<string>();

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

    public static Result Failure(IEnumerable<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        
        return new Result(false, errors.ToArray());
    }
}

public sealed class Result<T> : Result
{
    public T? Value { get; }

    private Result(bool succeeded, T? value, IReadOnlyList<string>? errors = null)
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

    public new static Result<T> Failure(IEnumerable<string> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        
        return new Result<T> (false, default, errors.ToArray());
    }
}