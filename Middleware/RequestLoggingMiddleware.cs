namespace MiddleWare.Middleware;

/// <summary>
/// Custom Middleware Example 1: Request Logging Middleware
/// 
/// This middleware demonstrates the basic structure of ASP.NET Core middleware.
/// It logs information about incoming HTTP requests.
/// </summary>
public class RequestLoggingMiddleware
{
    // RequestDelegate: This is a delegate that represents the next middleware in the pipeline.
    // It's essentially a function that takes HttpContext and returns a Task.
    // When you call _next(context), you're passing control to the next middleware.
    private readonly RequestDelegate _next;

    // ILogger: Used for logging messages. This is dependency injection at work.
    // ASP.NET Core automatically provides an ILogger instance when this middleware is registered.
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    // Constructor: This is called when the middleware is instantiated.
    // RequestDelegate _next: The next middleware in the pipeline chain.
    // ILogger<RequestLoggingMiddleware> logger: Logger instance for this middleware.
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        // Store the reference to the next middleware in the chain.
        // This allows us to call it later to continue the pipeline.
        _next = next;

        // Store the logger instance so we can use it in the InvokeAsync method.
        _logger = logger;
    }

    // InvokeAsync: This is the method that ASP.NET Core calls for each HTTP request.
    // HttpContext context: Contains all information about the current HTTP request and response.
    // Returns Task: Allows asynchronous processing (non-blocking I/O operations).
    public async Task InvokeAsync(HttpContext context)
    {
        // STEP 1: PRE-REQUEST PROCESSING
        // This code runs BEFORE the request is passed to the next middleware.
        // Think of this as "on the way in" - before the request reaches your controllers.

        // Get the current timestamp to measure how long the request takes.
        var startTime = DateTime.UtcNow;

        // Log the incoming request details.
        // HttpContext.Request contains information about the HTTP request:
        // - Method: GET, POST, PUT, DELETE, etc.
        // - Path: The URL path (e.g., "/api/users")
        // - QueryString: Query parameters (e.g., "?id=123")
        _logger.LogInformation(
            "Incoming Request: {Method} {Path}{QueryString}",
            context.Request.Method,           // HTTP method (GET, POST, etc.)
            context.Request.Path,              // URL path
            context.Request.QueryString        // Query string parameters
        );

        // Log the client's IP address.
        // RemoteIpAddress might be null if the request is from a proxy/load balancer.
        _logger.LogInformation("Client IP: {IP}", context.Connection.RemoteIpAddress?.ToString() ?? "Unknown");

        // STEP 2: CALL THE NEXT MIDDLEWARE
        // This is the CRITICAL line that passes control to the next middleware in the pipeline.
        // Without this, the request would stop here and never reach your controllers!
        // The 'await' keyword means we wait for the next middleware (and all subsequent ones) to complete.
        await _next(context);

        // STEP 3: POST-REQUEST PROCESSING
        // This code runs AFTER the request has been processed by all subsequent middleware
        // and controllers. Think of this as "on the way out" - after the response is generated.

        // Calculate how long the entire request took to process.
        var duration = DateTime.UtcNow - startTime;

        // Log the response details.
        // HttpContext.Response contains information about the HTTP response:
        // - StatusCode: HTTP status code (200, 404, 500, etc.)
        _logger.LogInformation(
            "Request Completed: {Method} {Path} - Status: {StatusCode} - Duration: {Duration}ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,      // HTTP status code (200, 404, 500, etc.)
            duration.TotalMilliseconds        // Total time taken in milliseconds
        );
    }
}

