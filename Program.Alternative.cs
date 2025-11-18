// ============================================================================
// ALTERNATIVE PROGRAM.CS - Using Extension Methods
// ============================================================================
// This file shows an alternative way to register middleware using extension methods.
// You can use this approach instead of the one in Program.cs for cleaner code.
// ============================================================================

using MiddleWare.Extensions;

// Uncomment the code below and comment out the corresponding lines in Program.cs
// to use extension methods instead of UseMiddleware<T>().

/*
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ============================================================================
// USING EXTENSION METHODS (CLEANER SYNTAX)
// ============================================================================

// Instead of: app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseExceptionHandling();

// Instead of: app.UseMiddleware<RequestLoggingMiddleware>();
app.UseRequestLogging();

// Instead of: app.UseMiddleware<AuthenticationMiddleware>();
app.UseApiKeyAuthentication();

// Instead of: app.UseMiddleware<RequestTimingMiddleware>();
app.UseRequestTiming();

// Optional: Add custom header using inline middleware
app.UseCustomHeader();

// Built-in middleware (unchanged)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.MapGet("/", () => "Welcome to ASP.NET Core Middleware Learning Project!");
app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

app.Run();
*/

// ============================================================================
// INLINE MIDDLEWARE EXAMPLE
// ============================================================================
// You can also create middleware directly in Program.cs without creating a class:

/*
app.Use(async (context, next) =>
{
    // This code runs before the next middleware
    var startTime = DateTime.UtcNow;
    
    // Call the next middleware
    await next(context);
    
    // This code runs after the next middleware
    var duration = DateTime.UtcNow - startTime;
    context.Response.Headers["X-Processing-Time"] = duration.TotalMilliseconds.ToString();
});
*/

// ============================================================================
// CONDITIONAL MIDDLEWARE EXAMPLE
// ============================================================================
// You can conditionally add middleware based on environment or configuration:

/*
if (app.Environment.IsDevelopment())
{
    // Only add this middleware in development
    app.UseMiddleware<DetailedLoggingMiddleware>();
}
*/

// ============================================================================
// BRANCHING MIDDLEWARE WITH Map()
// ============================================================================
// You can create separate middleware pipelines for different paths:

/*
// Middleware for /api paths
app.Map("/api", apiApp =>
{
    apiApp.UseMiddleware<ApiAuthenticationMiddleware>();
    apiApp.UseMiddleware<ApiLoggingMiddleware>();
    // ... more API-specific middleware
});

// Middleware for /admin paths
app.Map("/admin", adminApp =>
{
    adminApp.UseMiddleware<AdminAuthenticationMiddleware>();
    adminApp.UseMiddleware<AdminAuthorizationMiddleware>();
    // ... more admin-specific middleware
});
*/

