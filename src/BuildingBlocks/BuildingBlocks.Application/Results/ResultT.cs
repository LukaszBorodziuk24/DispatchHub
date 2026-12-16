namespace BuildingBlocks.Application.Results;

public sealed class Result<T> : Result,  IFailureResult<Result<T>>
{
    private readonly T? _value;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            "Cannot access the value of a failed result.");

    private Result(T? value, bool isSuccess, params Error[] errors)
        : base(isSuccess, errors)
    {
        if (isSuccess && value is null)
            throw new ArgumentNullException(nameof(value));

        _value = value;
    }

    public static Result<T> Success(T value)
        => new(value, true);

    public new static Result<T> Failure(params Error[] errors)
        => new(default, false, errors);
}