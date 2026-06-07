namespace BankingCredit.Application.Common.Results;

public class Result
{
    private readonly List<Error> _errors;

    protected Result(bool isSuccess, IEnumerable<Error> errors)
    {
        _errors = errors.ToList();

        if (isSuccess && _errors.Count > 0)
        {
            throw new ArgumentException("Um resultado de sucesso não pode conter erros.", nameof(errors));
        }

        if (!isSuccess && _errors.Count == 0)
        {
            throw new ArgumentException("Um resultado de falha deve conter pelo menos um erro.", nameof(errors));
        }

        IsSuccess = isSuccess;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public IReadOnlyCollection<Error> Errors => _errors.AsReadOnly();

    public static Result Success()
    {
        return new Result(true, []);
    }

    public static Result Failure(Error error)
    {
        return Failure([error]);
    }

    public static Result Failure(IEnumerable<Error> errors)
    {
        return new Result(false, errors);
    }
}

public sealed class Result<T> : Result
{
    private readonly T? _value;

    private Result(T value)
        : base(true, [])
    {
        _value = value;
    }

    private Result(IEnumerable<Error> errors)
        : base(false, errors)
    {
    }

    public T Value
    {
        get
        {
            if (IsFailure)
            {
                throw new InvalidOperationException("O valor de um resultado de falha não pode ser acessado.");
            }

            return _value!;
        }
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(value);
    }

    public static new Result<T> Failure(Error error)
    {
        return Failure([error]);
    }

    public static new Result<T> Failure(IEnumerable<Error> errors)
    {
        return new Result<T>(errors);
    }
}
