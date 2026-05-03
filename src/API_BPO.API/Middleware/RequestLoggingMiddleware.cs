using System.Diagnostics;

namespace API_BPO.API.Middleware;

/// <summary>
/// Registra métricas clave de cada petición HTTP:
/// método, ruta, código de respuesta y tiempo de procesamiento.
/// </summary>
public sealed class RequestLoggingMiddleware(
    RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var sw = Stopwatch.StartNew();
        var traceId = context.TraceIdentifier;

        try
        {
            await next(context);
        }
        finally
        {
            sw.Stop();
            var statusCode = context.Response.StatusCode;
            var level = statusCode >= 500 ? LogLevel.Error
                      : statusCode >= 400 ? LogLevel.Warning
                      : LogLevel.Information;

            logger.Log(level,
                "[{TraceId}] {Method} {Path} => {StatusCode} en {ElapsedMs}ms",
                traceId,
                context.Request.Method,
                context.Request.Path,
                statusCode,
                sw.ElapsedMilliseconds);
        }
    }
}
