namespace SupportHub.Business.Common;

public enum ServiceErrorType
{
    None,
    Validation,   // bad input, show on the form
    NotFound,     // 404
    Forbidden,    // 403
    Conflict,     // valid request, but not allowed in the current state (e.g. invalid status transition)
    Unauthorized  // 401: wrong credentials or locked account (API login)
}

public class ServiceResult
{
    public bool Succeeded { get; protected set; }
    public ServiceErrorType ErrorType { get; protected set; }
    public IReadOnlyList<string> Errors { get; protected set; } = Array.Empty<string>();
    public string? Error => Errors.FirstOrDefault();

    public static ServiceResult Ok() => new() { Succeeded = true };

    public static ServiceResult Fail(ServiceErrorType type, params string[] errors) =>
        new() { Succeeded = false, ErrorType = type, Errors = errors };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Value { get; private set; }

    public static ServiceResult<T> Ok(T value) => new() { Succeeded = true, Value = value };

    public static new ServiceResult<T> Fail(ServiceErrorType type, params string[] errors) =>
        new() { Succeeded = false, ErrorType = type, Errors = errors };

    public static ServiceResult<T> From(ServiceResult failure) =>
        new() { Succeeded = false, ErrorType = failure.ErrorType, Errors = failure.Errors };
}
