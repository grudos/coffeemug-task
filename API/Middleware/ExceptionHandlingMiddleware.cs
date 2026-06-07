using FluentValidation;
using InventoryManagement.Application.Common.Exceptions;
using System.Text.Json;

namespace InventoryManagement.API.Middleware;

/// <summary>
/// Catches unhandled exceptions from the request pipeline and returns a consistent JSON
/// error body with an appropriate HTTP status code
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                FormatValidationErrors(ve)),

            NotFoundException nfe => (
                StatusCodes.Status404NotFound,
                "Resource not found",
                nfe.Message),

            InsufficientStockException ise => (
                StatusCodes.Status422UnprocessableEntity,
                "Insufficient stock",
                ise.Message),

            ConflictException ce => (
                StatusCodes.Status409Conflict,
                "Conflict",
                ce.Message),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred",
                "Please contact support if the problem persists.")
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;

        var problem = new
        {
            title,
            status = statusCode,
            detail,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(problem, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }

    private static string FormatValidationErrors(ValidationException ve)
    {
        var errors = ve.Errors
            .Select(f => $"{f.PropertyName}: {f.ErrorMessage}")
            .ToList();
        return string.Join("; ", errors);
    }
}

/// <summary>
/// Extension method to register the middleware
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}