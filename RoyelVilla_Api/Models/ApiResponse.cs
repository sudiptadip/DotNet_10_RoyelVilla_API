namespace RoyelVilla_Api.Models
{
    public class ApiResponse<TData>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public TData? Data { get; set; }
        public object? Errors { get; set; }
        public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

        // Central factory method
        public static ApiResponse<TData> Create(
            bool success,
            int statusCode,
            string message,
            TData? data = default,
            object? errors = null)
        {
            return new ApiResponse<TData>
            {
                Success = success,
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Errors = errors,
                TimeStamp = DateTime.UtcNow
            };
        }


        public static ApiResponse<TData> OK(
            TData? data = default,
            string message = "Success")
            => Create(true, 200, message, data);

        public static ApiResponse<TData> Created(
            TData? data = default,
            string message = "Resource created successfully")
            => Create(true, 201, message, data);

        public static ApiResponse<TData> NotFound(
            string message = "Resource not found")
            => Create(false, 404, message);

        public static ApiResponse<TData> BadRequest(
            string message = "Bad request",
            object? errors = null)
            => Create(false, 400, message, default, errors);

        public static ApiResponse<TData> Conflict(
            string message = "Conflict occurred")
            => Create(false, 409, message);

        public static ApiResponse<TData> Unauthorized(
            string message = "Unauthorized")
            => Create(false, 401, message);

        public static ApiResponse<TData> Forbidden(
            string message = "Forbidden")
            => Create(false, 403, message);

        public static ApiResponse<TData> InternalServerError(
            string message = "Internal server error",
            object? errors = null)
            => Create(false, 500, message, default, errors);

        public static ApiResponse<TData> Error(
           int statusCode,
           string message,
           object? errors = null)
           => Create(false, statusCode, message, default, errors);

        public static ApiResponse<TData> NoContent(string message)
        {
            return new ApiResponse<TData>
            {
                Success = true,
                StatusCode = 204,
                Message = string.Empty,
                Data = default,
                Errors = null,
                TimeStamp = DateTime.UtcNow
            };
        }
    }
}