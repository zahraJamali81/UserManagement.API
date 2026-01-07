using System.Diagnostics;
using System.Text.Json;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);

            LogRequest(context, null, stopwatch.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            LogRequest(context, ex, stopwatch.ElapsedMilliseconds);
            throw;
        }
    }

    private void LogRequest(HttpContext context, Exception? exception, long elapsedMs)
    {
        var controller = context.GetRouteValue("controller")?.ToString();
        var action = context.GetRouteValue("action")?.ToString();

        var log = new
        {
            Controller = controller,
            Action = action,
            Method = context.Request.Method,
            StatusCode = context.Response.StatusCode,
            IsSuccess = exception == null && context.Response.StatusCode < 400,
            Error = exception?.Message,
            ElapsedMs = elapsedMs
        };

        if (exception == null)
            _logger.LogInformation(JsonSerializer.Serialize(log));
        else
            _logger.LogError(exception, JsonSerializer.Serialize(log));
    }
}
