namespace YouforceTalent.Application.Utils;

public class Result
{
    public bool IsSuccess => Error == null;
    public Error Error { get; }
    public object Data { get; }

    protected Result(Error error = null, object data = null)
    {
        Error = error;
        Data = data;
    }

    public static Result<T> Success<T>(T data)
    {
        return new Result<T>(null, data);
    }

    public static Result Success()
    {
        return new Result();
    }

    public static Result<T> Fail<T>(Error error)
    {
        return new Result<T>(error);
    }
    public static Result Fail(Error error)
    {
        return new Result(error);
    }

    public static Result Fail(string errorMessage)
    {
        return new Result(Errors.General.GeneralError(errorMessage));
    }
}

public class Result<T> : Result
{
    protected internal Result(Error error = null, T data = default)
        : base(error, data)
    {
    }
}
