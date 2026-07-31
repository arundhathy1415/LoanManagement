namespace LoanManagement.API.Common
{
    /// <summary>
    /// Outcome types a service can return. Controllers map these to the correct HTTP status code.
    /// </summary>
    public enum ServiceResultType
    {
        Ok,
        Created,
        NotFound,
        BadRequest,
        Unauthorized,
        Conflict
    }

    /// <summary>
    /// Non-generic result for operations that don't return data (e.g. a status update).
    /// </summary>
    public class ServiceResult
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public ServiceResultType ResultType { get; init; } = ServiceResultType.Ok;

        public static ServiceResult Ok(string message = "Operation successful.")
            => new() { Success = true, Message = message, ResultType = ServiceResultType.Ok };

        public static ServiceResult Fail(string message, ServiceResultType type = ServiceResultType.BadRequest)
            => new() { Success = false, Message = message, ResultType = type };

        public static ServiceResult NotFound(string message = "Resource not found.")
            => Fail(message, ServiceResultType.NotFound);

        public static ServiceResult BadRequest(string message)
            => Fail(message, ServiceResultType.BadRequest);

        public static ServiceResult Unauthorized(string message)
            => Fail(message, ServiceResultType.Unauthorized);

        public static ServiceResult Conflict(string message)
            => Fail(message, ServiceResultType.Conflict);
    }

    /// <summary>
    /// Generic result carrying a payload back to the controller on success.
    /// </summary>
    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; init; }

        public static ServiceResult<T> Ok(T data, string message = "Operation successful.")
            => new() { Success = true, Message = message, ResultType = ServiceResultType.Ok, Data = data };

        public static ServiceResult<T> Created(T data, string message = "Resource created.")
            => new() { Success = true, Message = message, ResultType = ServiceResultType.Created, Data = data };

        public new static ServiceResult<T> NotFound(string message = "Resource not found.")
            => new() { Success = false, Message = message, ResultType = ServiceResultType.NotFound };

        public new static ServiceResult<T> BadRequest(string message)
            => new() { Success = false, Message = message, ResultType = ServiceResultType.BadRequest };

        public new static ServiceResult<T> Unauthorized(string message)
            => new() { Success = false, Message = message, ResultType = ServiceResultType.Unauthorized };

        public new static ServiceResult<T> Conflict(string message)
            => new() { Success = false, Message = message, ResultType = ServiceResultType.Conflict };
    }
}
