namespace Wfe.Application.Common;

/// <summary>The outcome of a use case: a value on success, an <see cref="Common.Error"/> otherwise.</summary>
#pragma warning disable CA1000 // Static factories on the generic type are the intended API.
public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value)
        : base(null)
    {
        _value = value;
    }

    private Result(Error error)
        : base(error)
    {
    }

    /// <summary>The value. Reading it on a failed result is a bug.</summary>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("A failed result has no value.");

    public static Result<T> Success(T value) => new(value);

    public static new Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(error);
    }

#pragma warning disable CA2225 // Implicit conversions keep handlers readable; factories exist.
    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Failure(error);
#pragma warning restore CA2225
}
#pragma warning restore CA1000
