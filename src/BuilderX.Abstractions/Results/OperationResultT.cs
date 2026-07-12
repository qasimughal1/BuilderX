namespace BuilderX.Abstractions.Results;

public class OperationResult<T> : OperationResult
{
    public T Data { get; }

    private OperationResult(bool success, string message, T data)
        : base(success, message)
    {
        Data = data;
    }

    public static OperationResult<T> Ok(T data, string message = "")
    {
        return new OperationResult<T>(true, message, data);
    }

    public static OperationResult<T> Fail(string message)
    {
        return new OperationResult<T>(false, message, default(T));
    }
}