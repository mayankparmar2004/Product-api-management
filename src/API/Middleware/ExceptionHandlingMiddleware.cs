using Domain.Exceptions;
using FluentValidation;
using System.Text.Json;

namespace API.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await WriteAsync(context, 400, "Validation failed",
                ex.Errors.Select(x => x.ErrorMessage).Distinct().ToArray());
        }
        catch (NotFoundException ex)
        {
            await WriteAsync(context, 404, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteAsync(context, 401, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            await WriteAsync(context, 409, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await WriteAsync(context, 500, "An unexpected error occurred.");
        }
    }

    private static async Task WriteAsync(
        HttpContext context, int status, string detail, object? errors = null)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        var payload = new
        {
            type = "https://tools.ietf.org/html/rfc7807",
            title = status == 500 ? "Server Error" : "Request Error",
            status,
            detail,
            errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
