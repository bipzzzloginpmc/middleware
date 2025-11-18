using MiddleWare.Middleware;

// ============================================================================
// ASP.NET CORE MIDDLEWARE PIPELINE - DETAILED EXPLANATION
// ============================================================================
//
// WHAT IS MIDDLEWARE?
// -------------------
// Middleware is software components that are assembled into an application
// pipeline to handle requests and responses. Each middleware component can:
//   1. Choose whether to pass the request to the next component in the pipeline
//   2. Perform work before and/or after the next component in the pipeline
//
// MIDDLEWARE PIPELINE FLOW:
// -------------------------
// Request comes in
//    ↓
// Middleware 1 (Pre-processing)
//    ↓
// Middleware 2 (Pre-processing)
//    ↓
// Middleware 3 (Pre-processing)
//    ↓
// ... (more middleware)
//    ↓
// Controllers (Your application logic)
//    ↓
// Middleware 3 (Post-processing)
//    ↓
// Middleware 2 (Post-processing)
//    ↓
// Middleware 1 (Post-processing)
//    ↓
// Response goes out
//
// IMPORTANT: Order matters! Middleware executes in the order it's registered.
// ============================================================================

// Create a WebApplicationBuilder.
// This is the entry point for configuring your ASP.NET Core application.
// WebApplication.CreateBuilder(): Creates a builder with default settings.
var builder = WebApplication.CreateBuilder(args);

// Add services to the dependency injection container.
// Services are components that can be injected into your controllers and middleware.
builder.Services.AddControllers();  // Adds support for MVC controllers
builder.Services.AddEndpointsApiExplorer();  // Enables API exploration
builder.Services.AddSwaggerGen();  // Adds Swagger/OpenAPI documentation

// Build the application.
// This creates the WebApplication instance that will handle HTTP requests.
var app = builder.Build();

// ============================================================================
// MIDDLEWARE REGISTRATION
// ============================================================================
// Middleware is registered using extension methods like Use(), UseMiddleware(), etc.
// The order of registration determines the execution order!
//
// IMPORTANT RULES:
// 1. Middleware executes in the ORDER it's registered (top to bottom)
// 2. When a middleware calls await _next(context), control passes to the NEXT middleware
// 3. After the next middleware completes, control returns to the current middleware
// 4. If a middleware doesn't call _next(context), the pipeline stops (terminal middleware)
// ============================================================================

// ============================================================================
// MIDDLEWARE 1: Exception Handling (MUST BE FIRST!)
// ============================================================================
// Exception handling middleware should be registered FIRST so it can catch
// exceptions from ALL subsequent middleware and controllers.
//
// UseMiddleware<T>(): Registers a middleware class.
// The generic type parameter (T) is your middleware class.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Explanation:
// - When an exception occurs in any middleware or controller below,
//   it will bubble up and be caught by ExceptionHandlingMiddleware
// - This ensures all errors are handled consistently

// ============================================================================
// MIDDLEWARE 2: Request Logging
// ============================================================================
// This middleware logs all incoming requests and their details.
// It runs early in the pipeline to capture all requests.
app.UseMiddleware<RequestLoggingMiddleware>();

// Explanation:
// - Logs request details (method, path, IP address)
// - Logs response details (status code, duration)
// - Runs for ALL requests

// ============================================================================
// MIDDLEWARE 3: Authentication
// ============================================================================
// This middleware checks for API keys and blocks unauthorized requests.
// It should run before controllers to protect your endpoints.
app.UseMiddleware<AuthenticationMiddleware>();

// Explanation:
// - Checks for X-API-Key header
// - Validates the API key
// - Blocks requests without valid authentication
// - Allows public paths (/, /health, /swagger) to pass through

// ============================================================================
// MIDDLEWARE 4: Request Timing
// ============================================================================
// This middleware measures request processing time and adds it to response headers.
app.UseMiddleware<RequestTimingMiddleware>();

// Explanation:
// - Measures how long the request takes to process
// - Adds X-Response-Time-ms header to the response
// - Useful for performance monitoring

// ============================================================================
// BUILT-IN MIDDLEWARE EXAMPLES
// ============================================================================
// ASP.NET Core includes many built-in middleware components.
// Here are some common ones:

// Swagger/OpenAPI UI (for API documentation)
// Only enable in development environment for security.
if (app.Environment.IsDevelopment())
{
    // UseSwagger(): Enables Swagger JSON endpoint
    // UseSwaggerUI(): Enables Swagger UI (interactive API documentation)
    app.UseSwagger();
    app.UseSwaggerUI();
    // Explanation:
    // - Swagger provides interactive API documentation
    // - Access it at: http://localhost:5000/swagger
    // - Only available in development mode
}

// HTTPS Redirection
// Redirects HTTP requests to HTTPS for security.
app.UseHttpsRedirection();
// Explanation:
// - Automatically redirects http:// to https://
// - Important for production security

// Static Files Middleware
// Serves static files (HTML, CSS, JavaScript, images) from wwwroot folder.
app.UseStaticFiles();
// Explanation:
// - Serves files from the wwwroot directory
// - Example: /css/style.css serves wwwroot/css/style.css
// - Must be registered before UseRouting()

// Routing Middleware
// Determines which controller/endpoint should handle the request.
app.UseRouting();
// Explanation:
// - Analyzes the request URL and matches it to a route
// - Routes are defined in controllers or with MapGet/MapPost/etc.
// - Must be registered before UseEndpoints() or MapControllers()

// CORS (Cross-Origin Resource Sharing)
// Allows your API to be accessed from different domains (e.g., frontend apps).
// app.UseCors("AllowSpecificOrigin");
// Explanation:
// - Required when your frontend is on a different domain than your API
// - Must configure CORS policy first with AddCors()

// Authentication Middleware (Built-in)
// Handles user authentication (cookies, JWT tokens, etc.).
// app.UseAuthentication();
// Explanation:
// - Validates authentication tokens/cookies
// - Must be registered before UseAuthorization()

// Authorization Middleware (Built-in)
// Checks if the authenticated user has permission to access a resource.
// app.UseAuthorization();
// Explanation:
// - Enforces authorization policies
// - Must be registered after UseAuthentication()

// ============================================================================
// MIDDLEWARE 5: Response Modification (Optional - can be resource intensive)
// ============================================================================
// This middleware wraps responses in a standard format.
// Uncomment if you want to use it (note: it modifies all JSON responses).
// app.UseMiddleware<ResponseModificationMiddleware>();

// ============================================================================
// ENDPOINT MAPPING
// ============================================================================
// MapControllers(): Maps controller routes to endpoints.
// This connects your controllers to the routing system.
app.MapControllers();
// Explanation:
// - Scans for controllers and maps their routes
// - Example: [Route("api/[controller]")] on UsersController creates /api/users route
// - Must be called after UseRouting()

// Alternative: MapGet, MapPost, etc. for minimal APIs
// These allow you to define endpoints without controllers.
app.MapGet("/", () => "Welcome to ASP.NET Core Middleware Learning Project!");
app.MapGet("/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

// ============================================================================
// RUN THE APPLICATION
// ============================================================================
// Run(): Starts the web server and begins listening for HTTP requests.
// This is a blocking call - the application will run until stopped.
app.Run();

// ============================================================================
// MIDDLEWARE EXECUTION FLOW EXAMPLE
// ============================================================================
// When a request comes in for GET /api/users:
//
// 1. ExceptionHandlingMiddleware.InvokeAsync() starts
//    - try { ... }
//
// 2. RequestLoggingMiddleware.InvokeAsync() starts
//    - Logs: "Incoming Request: GET /api/users"
//    - Records start time
//
// 3. AuthenticationMiddleware.InvokeAsync() starts
//    - Checks for X-API-Key header
//    - Validates API key
//    - If valid, continues; if invalid, returns 401 and STOPS
//
// 4. RequestTimingMiddleware.InvokeAsync() starts
//    - Starts stopwatch
//
// 5. Routing middleware processes the request
//    - Matches /api/users to UsersController.GetUsers()
//
// 6. UsersController.GetUsers() executes
//    - Returns list of users
//
// 7. RequestTimingMiddleware.InvokeAsync() continues
//    - Stops stopwatch
//    - Adds X-Response-Time-ms header
//
// 8. RequestLoggingMiddleware.InvokeAsync() continues
//    - Logs: "Request Completed: GET /api/users - Status: 200 - Duration: 45ms"
//
// 9. ExceptionHandlingMiddleware.InvokeAsync() continues
//    - No exception occurred, so catch block is skipped
//
// 10. Response is sent to client
// ============================================================================

