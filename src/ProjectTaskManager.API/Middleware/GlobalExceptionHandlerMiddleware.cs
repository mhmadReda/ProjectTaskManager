using System.Net;
using System.Text.Json;
using ProjectTaskManager.Application.Common;

namespace ProjectTaskManager.API.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message, errors) = exception switch
        {
            NotFoundException => ((int)HttpStatusCode.NotFound, exception.Message, new List<string>()),
            ValidationException ve => ((int)HttpStatusCode.BadRequest, ve.Message, ve.Errors),
            UnauthorizedException => ((int)HttpStatusCode.Unauthorized, exception.Message, new List<string>()),
            _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred.", new List<string> { exception.Message })
        };

        context.Response.StatusCode = statusCode;

        var response = new ApiResponse
        {
            Success = false,
            Message = message,
            Errors = errors
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(json);
    }
}
