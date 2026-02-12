namespace Clinic.Application.Common;

/// <summary>
/// Result pattern for operation outcomes with consistent error handling.
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public Error? Error { get; }

    private Result(T value)
    {
        IsSuccess = true;
        Value = value;
        Error = null;
    }

    private Result(Error error)
    {
        IsSuccess = false;
        Value = default;
        Error = error;
    }

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(Error error) => new(error);
    public static Result<T> Failure(string code, string message) => new(new Error(code, message));
}

/// <summary>
/// Result for operations that don't return a value.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public Error? Error { get; }

    private Result()
    {
        IsSuccess = true;
        Error = null;
    }

    private Result(Error error)
    {
        IsSuccess = false;
        Error = error;
    }

    public static Result Success() => new();
    public static Result Failure(Error error) => new(error);
    public static Result Failure(string code, string message) => new(new Error(code, message));
}

/// <summary>
/// Error details for failed operations.
/// </summary>
public record Error(string Code, string Message, Dictionary<string, string[]>? ValidationErrors = null)
{
    public static Error NotFound(string entity, Guid id) =>
        new("NotFound", $"{entity} with ID '{id}' was not found.");

    public static Error Validation(Dictionary<string, string[]> errors) =>
        new("ValidationFailed", "One or more validation errors occurred.", errors);

    public static Error Conflict(string message) =>
        new("Conflict", message);

    public static Error Unauthorized(string message = "Unauthorized access.") =>
        new("Unauthorized", message);

    public static Error Forbidden(string message = "Access forbidden.") =>
        new("Forbidden", message);

    public static Error Internal(string message = "An internal error occurred.") =>
        new("InternalError", message);
}
