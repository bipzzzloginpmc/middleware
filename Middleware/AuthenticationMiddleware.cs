namespace MiddleWare.Middleware;

/// <summary>
/// Custom Middleware Example 4: Simple Authentication Middleware
/// 
/// This middleware demonstrates conditional request processing based on request properties.
/// It checks for an API key in the request headers and blocks requests without it.
/// </summary>
public class AuthenticationMiddleware
{
    // RequestDelegate: Reference to the next middleware in the pipeline.
    private readonly RequestDelegate _next;

    // ILogger: For logging authentication attempts.
    private readonly ILogger<AuthenticationMiddleware> _logger;

    // Constructor: Receives dependencies via dependency injection.
    public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    // InvokeAsync: Called for each HTTP request.
    public async Task InvokeAsync(HttpContext context)
    {
        // STEP 1: CHECK IF THE REQUEST NEEDS AUTHENTICATION
        // Some paths might be public (like /health, /swagger, etc.)
        // We can skip authentication for these paths.

        // Get the request path (e.g., "/api/users", "/health", "/swagger")
        var path = context.Request.Path.Value?.ToLower() ?? "";

        // Define public paths that don't require authentication.
        // These are paths that anyone can access without an API key.
        var publicPaths = new[] { "/", "/health", "/swagger", "/api/public" };

        // Check if the current path is in the list of public paths.
        // Any(): LINQ method that returns true if any element matches the condition.
        // Contains(path): Checks if the path is in the publicPaths array.
        bool isPublicPath = publicPaths.Any(publicPath => path.StartsWith(publicPath));

        // STEP 2: AUTHENTICATE THE REQUEST (if not a public path)
        if (!isPublicPath)
        {
            // Try to get the API key from the request headers.
            // Headers: Collection of HTTP request headers.
            // TryGetValue: Attempts to get a header value. Returns true if found, false otherwise.
            // "X-API-Key": Custom header name for the API key.
            // out var apiKey: If the header exists, its value is stored in the apiKey variable.
            if (!context.Request.Headers.TryGetValue("X-API-Key", out var apiKey))
            {
                // API key header is missing.

                // Log the unauthorized access attempt.
                _logger.LogWarning("Unauthorized access attempt: Missing API key for path {Path}", path);

                // Set the HTTP status code to 401 Unauthorized.
                // This tells the client that authentication is required.
                context.Response.StatusCode = 401;

                // Set the Content-Type header to indicate we're sending JSON.
                context.Response.ContentType = "application/json";

                // Create an error response object.
                var errorResponse = new
                {
                    StatusCode = 401,
                    Message = "Unauthorized: API key is required. Please include 'X-API-Key' header.",
                    Timestamp = DateTime.UtcNow
                };

                // Serialize and write the error response.
                await System.Text.Json.JsonSerializer.SerializeAsync(
                    context.Response.Body,
                    errorResponse,
                    new System.Text.Json.JsonSerializerOptions { WriteIndented = true }
                );

                // IMPORTANT: Return early - don't call _next(context)!
                // This stops the request from proceeding to the next middleware.
                // The request pipeline ends here, and the 401 response is sent to the client.
                return;
            }

            // STEP 3: VALIDATE THE API KEY
            // In a real application, you would check this against a database or configuration.
            // For this example, we'll use a simple hardcoded key (NOT recommended for production!).

            // Expected API key (in production, this would come from secure storage).
            const string validApiKey = "my-secret-api-key-12345";

            // Compare the provided API key with the valid one.
            // StringComparison.Ordinal: Performs a case-sensitive comparison.
            if (!string.Equals(apiKey.ToString(), validApiKey, StringComparison.Ordinal))
            {
                // API key is invalid.

                // Log the failed authentication attempt.
                _logger.LogWarning("Invalid API key provided for path {Path}", path);

                // Set the HTTP status code to 401 Unauthorized.
                context.Response.StatusCode = 401;

                // Set the Content-Type header.
                context.Response.ContentType = "application/json";

                // Create an error response.
                var errorResponse = new
                {
                    StatusCode = 401,
                    Message = "Unauthorized: Invalid API key.",
                    Timestamp = DateTime.UtcNow
                };

                // Serialize and write the error response.
                await System.Text.Json.JsonSerializer.SerializeAsync(
                    context.Response.Body,
                    errorResponse,
                    new System.Text.Json.JsonSerializerOptions { WriteIndented = true }
                );

                // Return early - stop the request pipeline.
                return;
            }

            // STEP 4: AUTHENTICATION SUCCESSFUL
            // If we reach here, the API key is valid.
            // Log the successful authentication.
            _logger.LogInformation("Authenticated request for path {Path}", path);
        }

        // STEP 5: CONTINUE TO NEXT MIDDLEWARE
        // If authentication passed (or path is public), continue to the next middleware.
        // This allows the request to proceed to controllers and other middleware.
        await _next(context);
    }
}

