namespace SmartFinance.API.Shared;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public int StatusCode { get; set; }
    public List<string> Errors { get; set; }

    private ApiResponse() { }

    public static ApiResponse<T> SuccessResponse(T data, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = statusCode,
            Errors = null
        };
    }

    public static ApiResponse<T> FailureResponse(string message, int statusCode = 400, List<string> errors = null)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default(T),
            StatusCode = statusCode,
            Errors = errors ?? new List<string> { message }
        };
    }

    public static ApiResponse<T> FailureResponse(List<string> errors, string message = "Validation failed", int statusCode = 400)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            Data = default(T),
            StatusCode = statusCode,
            Errors = errors
        };
    }
}
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public int StatusCode { get; set; }
    public List<string> Errors { get; set; }

    public static ApiResponse SuccessResponse(string message = "Success", int statusCode = 200)
    {
        return new ApiResponse
        {
            Success = true,
            Message = message,
            StatusCode = statusCode,
            Errors = null
        };
    }

    public static ApiResponse FailureResponse(string message, int statusCode = 400, List<string> errors = null)
    {
        return new ApiResponse
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Errors = errors ?? new List<string> { message }
        };
    }
}