namespace MiddleWare.Middleware;

/// <summary>
/// Custom Middleware Example 5: Response Modification Middleware
/// 
/// This middleware demonstrates how to read and modify the response body.
/// It wraps the response in a standard format with metadata.
/// </summary>
public class ResponseModificationMiddleware
{
    // RequestDelegate: Reference to the next middleware in the pipeline.
    private readonly RequestDelegate _next;

    // Constructor: Receives the next middleware via dependency injection.
    public ResponseModificationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // InvokeAsync: Called for each HTTP request.
    public async Task InvokeAsync(HttpContext context)
    {
        // STEP 1: REPLACE THE RESPONSE BODY STREAM
        // By default, ASP.NET Core writes directly to the response stream.
        // To modify the response, we need to intercept it.
        // We'll replace the original stream with a MemoryStream that we can read later.

        // Get the original response body stream.
        // Response.Body: The stream where the response is written.
        var originalBodyStream = context.Response.Body;

        // Create a new MemoryStream to capture the response.
        // MemoryStream: A stream that stores data in memory (RAM).
        // This allows us to read what was written to the response.
        using var responseBody = new MemoryStream();

        // Replace the response body with our MemoryStream.
        // Now, when subsequent middleware/controllers write to context.Response.Body,
        // they'll actually be writing to our MemoryStream.
        context.Response.Body = responseBody;

        // STEP 2: CALL THE NEXT MIDDLEWARE
        // Let the request proceed through the pipeline.
        // Controllers and other middleware will write their response to our MemoryStream.
        await _next(context);

        // STEP 3: READ THE RESPONSE THAT WAS WRITTEN
        // After the next middleware completes, read what was written to the response.

        // Reset the stream position to the beginning.
        // When data is written to a stream, the position moves forward.
        // We need to go back to the start to read it.
        responseBody.Seek(0, SeekOrigin.Begin);

        // Read the entire response body into a string.
        // StreamReader: Helper class for reading text from streams.
        // ReadToEndAsync(): Reads all text from the current position to the end.
        var responseBodyText = await new StreamReader(responseBody).ReadToEndAsync();

        // Reset the stream position again (we'll need to write to it).
        responseBody.Seek(0, SeekOrigin.Begin);

        // STEP 4: MODIFY THE RESPONSE
        // Now we can modify the response before sending it to the client.

        // Check if the response is JSON (common for API responses).
        // ContentType: The MIME type of the response (e.g., "application/json").
        bool isJsonResponse = context.Response.ContentType?.Contains("application/json") ?? false;

        if (isJsonResponse && !string.IsNullOrWhiteSpace(responseBodyText))
        {
            // Wrap the original response in a standard format.
            // This is useful for APIs that want consistent response structure.
            var wrappedResponse = new
            {
                // Success: Indicates if the request was successful.
                // Status codes 200-299 are considered successful.
                Success = context.Response.StatusCode >= 200 && context.Response.StatusCode < 300,

                // StatusCode: The HTTP status code.
                StatusCode = context.Response.StatusCode,

                // Data: The original response data (parsed from JSON).
                // In a real scenario, you might want to parse and validate this.
                Data = responseBodyText,

                // Timestamp: When the response was generated.
                Timestamp = DateTime.UtcNow,

                // RequestId: A unique identifier for this request (useful for logging/debugging).
                // TraceIdentifier: ASP.NET Core automatically generates this for each request.
                RequestId = context.TraceIdentifier
            };

            // Serialize the wrapped response to JSON.
            var jsonResponse = System.Text.Json.JsonSerializer.Serialize(
                wrappedResponse,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true }
            );

            // Clear the original response body.
            // SetLength(0): Clears the stream and resets its length to 0.
            responseBody.SetLength(0);

            // Write the modified response to the stream.
            // GetBytes(): Converts the JSON string to a byte array.
            // WriteAsync(): Writes bytes to the stream.
            await responseBody.WriteAsync(System.Text.Encoding.UTF8.GetBytes(jsonResponse));
        }

        // STEP 5: COPY THE MODIFIED RESPONSE TO THE ORIGINAL STREAM
        // Now we need to copy our modified response to the original response stream
        // so it gets sent to the client.

        // Reset the stream position to the beginning again.
        responseBody.Seek(0, SeekOrigin.Begin);

        // Copy the entire MemoryStream to the original response body stream.
        // CopyToAsync(): Efficiently copies data from one stream to another.
        // This sends the response to the client.
        await responseBody.CopyToAsync(originalBodyStream);
    }
}

