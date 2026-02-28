using SmartFinance.API.Shared;
using SmartFinance.API.Shared.Exceptions;
using System.Net;
using System.Text.Json;

namespace SmartFinance.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _requestDelegate;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate request, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _requestDelegate = request;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _requestDelegate(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An error occurred: {Message}", exception.Message);

        var response = context.Response;
        response.ContentType = "application/json";

        string jsonResponse;

        switch (exception)
        {
            case NotFoundException notFound:
                response.StatusCode = (int)HttpStatusCode.NotFound;
                jsonResponse = JsonSerializer.Serialize(ApiResponse<object>.FailureResponse(notFound.Message, (int)HttpStatusCode.NotFound));
                break;

            case BusinessRuleException businessRule:
                response.StatusCode = (int)HttpStatusCode.BadRequest;
                jsonResponse = JsonSerializer.Serialize(
                    ApiResponse<object>.FailureResponse(businessRule.Message, (int)HttpStatusCode.BadRequest)
                );
                break;

            case UnauthorizedException unauthorized:
                response.StatusCode = (int)HttpStatusCode.Unauthorized;
                jsonResponse = JsonSerializer.Serialize(
                    ApiResponse<object>.FailureResponse(unauthorized.Message, (int)HttpStatusCode.Unauthorized)
                );
                break;

            default:
                response.StatusCode = (int)HttpStatusCode.InternalServerError;
                jsonResponse = JsonSerializer.Serialize(
                    ApiResponse<object>.FailureResponse(
                        "An unexpected error occurred. Please try again later.",
                        (int)HttpStatusCode.InternalServerError)
                );
                break;
        }

        await response.WriteAsync(jsonResponse);
    }
}
