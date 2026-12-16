namespace BuildingBlocks.Application.Results;

public class Result : IFailureResult<Result>
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public IReadOnlyList<Error> Errors { get; }

    private protected Result(bool isSuccess, params Error[] errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (isSuccess && errors.Length > 0)
            throw new ArgumentException("Successful result cannot contain errors.");

        if (!isSuccess && errors.Length == 0)
            throw new ArgumentException("Failed result must contain errors.");

        if (errors.Any(error => error is null))
            throw new ArgumentException("Errors cannot contain null values.");

        IsSuccess = isSuccess;
        Errors = Array.AsReadOnly(errors.ToArray());
    }

    public static Result Success()
        => new(true);

    public static Result Failure(params Error[] errors)
        => new(false, errors);
}