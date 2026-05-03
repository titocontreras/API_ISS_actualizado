namespace API_BPO.Application.Common;

public sealed class ServiceResult
{
    public bool IsSuccess { get; private init; }
    public string? Message { get; private init; }
    public IReadOnlyList<string> Errors { get; private init; } = [];

    public static ServiceResult Success(string message = "OK") =>
        new() { IsSuccess = true, Message = message };

    public static ServiceResult Failure(string message) =>
        new() { IsSuccess = false, Message = message };

    public static ServiceResult Failure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, Message = "Operation failed", Errors = errors.ToList().AsReadOnly() };
}

public sealed class ServiceResult<T>
{
    public bool IsSuccess { get; private init; }
    public string? Message { get; private init; }
    public T? Data { get; private init; }
    public IReadOnlyList<string> Errors { get; private init; } = [];

    public static ServiceResult<T> Success(T data, string message = "OK") =>
        new() { IsSuccess = true, Data = data, Message = message };

    public static ServiceResult<T> Failure(string message) =>
        new() { IsSuccess = false, Message = message };

    public static ServiceResult<T> Failure(IEnumerable<string> errors) =>
        new() { IsSuccess = false, Message = "Operation failed", Errors = errors.ToList().AsReadOnly() };
}
