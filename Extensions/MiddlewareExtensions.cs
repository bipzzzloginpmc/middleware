using MiddleWare.Middleware;

namespace MiddleWare.Extensions;

/// <summary>
/// Extension Methods for Middleware Registration
/// 
/// Extension methods provide a cleaner way to register middleware.
/// Instead of: app.UseMiddleware<RequestLoggingMiddleware>();
/// You can write: app.UseRequestLogging();
/// 
/// This is how built-in middleware like UseRouting(), UseAuthentication() work.
/// </summary>
public static class MiddlewareExtensions
{
    /// <summary>
    /// Extension method to register RequestLoggingMiddleware.
    /// 
    /// Usage: app.UseRequestLogging();
    /// 
    /// This is equivalent to: app.UseMiddleware<RequestLoggingMiddleware>();
    /// </summary>
    /// <param name="app">The IApplicationBuilder instance</param>
    /// <returns>The IApplicationBuilder for method chaining</returns>
    public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
    {
        // UseMiddleware<T>(): Registers the middleware class.
        // The generic type parameter specifies which middleware to use.
        // ASP.NET Core will automatically:
        //   1. Create an instance of RequestLoggingMiddleware
        //   2. Inject the next RequestDelegate
        //   3. Inject the ILogger<RequestLoggingMiddleware>
        //   4. Add it to the middleware pipeline
        return app.UseMiddleware<RequestLoggingMiddleware>();
        
        // Return the IApplicationBuilder to allow method chaining:
        // app.UseRequestLogging().UseSomethingElse();
    }

    /// <summary>
    /// Extension method to register RequestTimingMiddleware.
    /// 
    /// Usage: app.UseRequestTiming();
    /// </summary>
    public static IApplicationBuilder UseRequestTiming(this IApplicationBuilder app)
    {
        return app.UseMiddleware<RequestTimingMiddleware>();
    }

    /// <summary>
    /// Extension method to register ExceptionHandlingMiddleware.
    /// 
    /// Usage: app.UseExceptionHandling();
    /// </summary>
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }

    /// <summary>
    /// Extension method to register AuthenticationMiddleware.
    /// 
    /// Usage: app.UseApiKeyAuthentication();
    /// </summary>
    public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder app)
    {
        return app.UseMiddleware<AuthenticationMiddleware>();
    }

    /// <summary>
    /// Extension method to register ResponseModificationMiddleware.
    /// 
    /// Usage: app.UseResponseModification();
    /// </summary>
    public static IApplicationBuilder UseResponseModification(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ResponseModificationMiddleware>();
    }

    // ============================================================================
    // ADVANCED: Inline Middleware with Use()
    // ============================================================================
    // You can also create middleware inline using Use() method.
    // This is useful for simple middleware that doesn't need its own class.
    
    /// <summary>
    /// Example of inline middleware using Use() method.
    /// 
    /// Usage: app.UseCustomHeader();
    /// 
    /// This adds a custom header to all responses without creating a separate class.
    /// </summary>
    public static IApplicationBuilder UseCustomHeader(this IApplicationBuilder app)
    {
        // Use(): Registers inline middleware using a lambda function.
        // The lambda receives:
        //   - HttpContext context: The current HTTP context
        //   - RequestDelegate next: The next middleware in the pipeline
        return app.Use(async (context, next) =>
        {
            // PRE-PROCESSING: Add a custom header before processing the request
            context.Response.Headers["X-Custom-Header"] = "My Custom Value";
            
            // Call the next middleware
            await next(context);
            
            // POST-PROCESSING: Can add more headers or modify response here
            context.Response.Headers["X-Processed-By"] = "CustomHeaderMiddleware";
        });
    }
}

