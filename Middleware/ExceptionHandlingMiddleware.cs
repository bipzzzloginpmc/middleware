namespace MiddleWare.Middleware;

/// <summary>
/// Custom Middleware Example 3: Exception Handling Middleware
/// 
/// This middleware catches exceptions that occur in subsequent middleware or controllers.
/// It demonstrates error handling and modifying the response when errors occur.
/// </summary>
public class ExceptionHandlingMiddleware
{
    // RequestDelegate: Reference to the next middleware in the pipeline.
    private readonly RequestDelegate _next;

    // ILogger: For logging exceptions and errors.
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    // Constructor: Receives dependencies via dependency injection.
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // InvokeAsync: Called for each HTTP request.
    public async Task InvokeAsync(HttpContext context)
    {
        // Wrap the next middleware call in a try-catch block.
        // This allows us to catch any exceptions that occur downstream.
        try
        {
            // Call the next middleware.
            // If an exception occurs in any subsequent middleware or controller,
            // it will bubble up and be caught by our catch block.
            await _next(context);
        }
        catch (Exception ex)
        {
            // STEP 1: LOG THE EXCEPTION
            // Log the exception details for debugging and monitoring.
            // LogError: Logs at the Error level (more severe than Information or Warning).
            // ex: The exception object containing error details (message, stack trace, etc.).
            _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);

            // STEP 2: HANDLE THE EXCEPTION
            // Call our custom method to handle the exception and generate an appropriate response.
            await HandleExceptionAsync(context, ex);
        }
    }

    // Helper method to handle exceptions and generate error responses.
    // HttpContext context: The current HTTP context (request/response).
    // Exception exception: The exception that was caught.
    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Determine the HTTP status code based on the exception type.
        // Different exceptions should return different status codes:
        // - 400 Bad Request: Client made an invalid request
        // - 404 Not Found: Resource not found
        // - 500 Internal Server Error: Server-side error
        int statusCode = exception switch
        {
            ArgumentNullException => 400,        // Bad Request
            ArgumentException => 400,             // Bad Request
            KeyNotFoundException => 404,          // Not Found
            UnauthorizedAccessException => 401,   // Unauthorized
            _ => 500                             // Internal Server Error (default)
        };

        // Set the HTTP response status code.
        // This tells the client what type of error occurred.
        context.Response.StatusCode = statusCode;

        // Set the Content-Type header to indicate we're sending JSON.
        // "application/json": Standard MIME type for JSON data.
        context.Response.ContentType = "application/json";

        // Create an error response object.
        // This will be serialized to JSON and sent to the client.
        var errorResponse = new
        {
            // StatusCode: The HTTP status code (400, 404, 500, etc.)
            StatusCode = statusCode,

            // Message: A user-friendly error message.
            // In production, you might want to hide detailed error messages for security.
            Message = exception.Message,

            // StackTrace: Detailed error information (usually only in development).
            // In production, you might want to exclude this for security reasons.
            StackTrace = exception.StackTrace,

            // Timestamp: When the error occurred.
            Timestamp = DateTime.UtcNow
        };

        // Serialize the error response object to JSON and write it to the response body.
        // System.Text.Json.JsonSerializer: Built-in JSON serializer in .NET.
        // Serialize: Converts the object to a JSON string.
        // context.Response.Body: The stream where the response body is written.
        // await: Wait for the write operation to complete.
        await System.Text.Json.JsonSerializer.SerializeAsync(
            context.Response.Body,    // Destination stream (response body)
            errorResponse,            // Object to serialize
            new System.Text.Json.JsonSerializerOptions
            {
                // WriteIndented: Format JSON with indentation (easier to read).
                // Set to false in production for smaller response size.
                WriteIndented = true
            }
        );
    }
}

