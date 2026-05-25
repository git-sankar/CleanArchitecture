namespace CleanArchitecture.Application.Common.Results;

/// <summary>
/// Generic Result pattern for handlers.
/// Encapsulates success/failure responses without throwing exceptions.
/// </summary>
/// <typeparam name="T">The response data type on success</typeparam>
public sealed class Result<T>
{
    /// <summary>
    /// Indicates whether the operation succeeded
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// The response value on success (null if failed)
    /// </summary>
    public T? Value { get; private set; }

    /// <summary>
    /// Error details on failure (null if succeeded)
    /// </summary>
    public Error? Error { get; private set; }

    private Result() { }

    /// <summary>
    /// Creates a success result
    /// </summary>
    public static Result<T> Success(T value) =>
        new() { IsSuccess = true, Value = value };

    /// <summary>
    /// Creates a failure result
    /// </summary>
    public static Result<T> Failure(Error error) =>
        new() { IsSuccess = false, Error = error };
}

/// <summary>
/// Non-generic Result helper class
/// </summary>
public static class Result
{
    /// <summary>
    /// Creates a success result with specified value
    /// </summary>
    public static Result<T> Success<T>(T value) =>
        Result<T>.Success(value);

    /// <summary>
    /// Creates a failure result with specified error
    /// </summary>
    public static Result<T> Failure<T>(Error error) =>
        Result<T>.Failure(error);
}

/// <summary>
/// Represents an error that occurred during operation execution
/// </summary>
public sealed class Error
{
    /// <summary>
    /// The error message
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// Optional error code for categorization
    /// </summary>
    public string? Code { get; set; }

    public Error(string message, string? code = null)
    {
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Code = code;
    }

    public override string ToString() =>
        Code is not null ? $"{Code}: {Message}" : Message;
}
