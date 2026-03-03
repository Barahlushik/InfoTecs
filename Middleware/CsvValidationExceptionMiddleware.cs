using InfoTecs.Validator.Exceptions;

namespace InfoTecs.Middleware;

public class CsvValidationExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CsvValidationExceptionMiddleware> _logger;

    public CsvValidationExceptionMiddleware(
        RequestDelegate next,
        ILogger<CsvValidationExceptionMiddleware> logger)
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
        catch (CsvValidationException ex)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                error = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred.");

            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Internal server error."
            });
        }
    }
}