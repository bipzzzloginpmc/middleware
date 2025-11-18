namespace MiddleWare.Middleware;

/// <summary>
/// Custom Middleware Example 2: Request Timing Middleware
/// 
/// This middleware adds a custom header to the response showing how long the request took.
/// It demonstrates how to modify the response headers.
/// </summary>
public class RequestTimingMiddleware
{
    // RequestDelegate: Reference to the next middleware in the pipeline.
    private readonly RequestDelegate _next;

    // Constructor: Receives the next middleware via dependency injection.
    public RequestTimingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // InvokeAsync: Called for each HTTP request.
    public async Task InvokeAsync(HttpContext context)
    {
        // Record the start time before processing the request.
        // Stopwatch provides more precise timing than DateTime.
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        // Call the next middleware in the pipeline.
        // This will process the request (go through controllers, etc.)
        await _next(context);

        // Stop the stopwatch after the request has been processed.
        stopwatch.Stop();

        // Add a custom HTTP header to the response.
        // Response.Headers: Collection of HTTP response headers.
        // Headers are key-value pairs sent back to the client.
        // "X-Response-Time-ms": Custom header name (X- prefix indicates custom/non-standard header).
        // stopwatch.ElapsedMilliseconds.ToString(): Convert the elapsed time to milliseconds as a string.
        context.Response.Headers["X-Response-Time-ms"] = stopwatch.ElapsedMilliseconds.ToString();

        // Note: You can add multiple headers if needed:
        // context.Response.Headers["X-Custom-Header-1"] = "Value1";
        // context.Response.Headers["X-Custom-Header-2"] = "Value2";
    }
}

