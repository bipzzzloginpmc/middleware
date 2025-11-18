# ASP.NET Core Middleware - Complete Learning Guide

This project demonstrates how ASP.NET Core middleware works with detailed line-by-line explanations.

## 📚 Table of Contents

1. [What is Middleware?](#what-is-middleware)
2. [How Middleware Works](#how-middleware-works)
3. [Middleware Pipeline](#middleware-pipeline)
4. [Middleware Examples in This Project](#middleware-examples)
5. [Running the Project](#running-the-project)
6. [Testing the Middleware](#testing-the-middleware)
7. [Key Concepts](#key-concepts)

## 🎯 What is Middleware?

Middleware is software components that are assembled into an application pipeline to handle HTTP requests and responses. Each middleware component can:

- **Process the request** before it reaches your controllers
- **Process the response** after your controllers generate it
- **Pass control** to the next middleware in the pipeline
- **Short-circuit the pipeline** by not calling the next middleware

Think of middleware as a series of filters that requests pass through, like an assembly line in a factory.

## 🔄 How Middleware Works

### Basic Structure

Every middleware has this basic structure:

```csharp
public class MyMiddleware
{
    private readonly RequestDelegate _next;  // Reference to next middleware
    
    public MyMiddleware(RequestDelegate next)
    {
        _next = next;  // Store reference to next middleware
    }
    
    public async Task InvokeAsync(HttpContext context)
    {
        // PRE-PROCESSING: Code here runs BEFORE the next middleware
        // (e.g., logging, authentication, validation)
        
        await _next(context);  // Pass control to next middleware
        
        // POST-PROCESSING: Code here runs AFTER the next middleware
        // (e.g., response modification, cleanup)
    }
}
```

### The Request Pipeline Flow

```
Request In
    ↓
Middleware 1 (Pre-processing)
    ↓
Middleware 2 (Pre-processing)
    ↓
Middleware 3 (Pre-processing)
    ↓
Controllers (Your Application Logic)
    ↓
Middleware 3 (Post-processing)
    ↓
Middleware 2 (Post-processing)
    ↓
Middleware 1 (Post-processing)
    ↓
Response Out
```

**Key Point**: Middleware executes in a "nested" fashion. The first middleware's post-processing runs LAST.

## 🏗️ Middleware Pipeline

### Registration Order Matters!

Middleware executes in the order it's registered in `Program.cs`:

```csharp
app.UseMiddleware<Middleware1>();  // Executes first
app.UseMiddleware<Middleware2>();  // Executes second
app.UseMiddleware<Middleware3>();  // Executes third
```

### Execution Flow Example

If you register three middleware components:

1. **Middleware1** starts (pre-processing)
2. **Middleware2** starts (pre-processing)
3. **Middleware3** starts (pre-processing)
4. **Controllers** execute
5. **Middleware3** finishes (post-processing)
6. **Middleware2** finishes (post-processing)
7. **Middleware1** finishes (post-processing)

## 📦 Middleware Examples in This Project

### 1. RequestLoggingMiddleware

**Purpose**: Logs all incoming requests and their details.

**What it does**:
- Logs request method, path, and query string
- Logs client IP address
- Measures request duration
- Logs response status code

**Key Learning Points**:
- How to access request information (`context.Request`)
- How to measure execution time
- Pre-processing and post-processing in the same middleware

### 2. RequestTimingMiddleware

**Purpose**: Adds response time to HTTP headers.

**What it does**:
- Measures request processing time using `Stopwatch`
- Adds `X-Response-Time-ms` header to response

**Key Learning Points**:
- How to modify response headers (`context.Response.Headers`)
- Using `Stopwatch` for precise timing

### 3. ExceptionHandlingMiddleware

**Purpose**: Catches and handles exceptions globally.

**What it does**:
- Catches all unhandled exceptions
- Logs exception details
- Returns appropriate HTTP status codes
- Sends JSON error responses

**Key Learning Points**:
- Exception handling with try-catch
- How to modify response when errors occur
- Different status codes for different exception types
- **MUST be registered first** to catch exceptions from all middleware

### 4. AuthenticationMiddleware

**Purpose**: Validates API keys and protects endpoints.

**What it does**:
- Checks for `X-API-Key` header
- Validates the API key
- Blocks unauthorized requests (returns 401)
- Allows public paths without authentication

**Key Learning Points**:
- How to short-circuit the pipeline (don't call `_next()`)
- Conditional middleware execution
- Reading request headers
- Setting response status codes and body

### 5. ResponseModificationMiddleware

**Purpose**: Wraps all JSON responses in a standard format.

**What it does**:
- Intercepts response body
- Wraps original response with metadata
- Adds success status, timestamp, and request ID

**Key Learning Points**:
- How to read and modify response body
- Working with streams (`MemoryStream`)
- Serializing/deserializing JSON

## 🚀 Running the Project

1. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

2. **Run the application**:
   ```bash
   dotnet run
   ```

3. **Open in browser**:
   - Swagger UI: `http://localhost:5000/swagger` (or `https://localhost:5001/swagger`)
   - Health check: `http://localhost:5000/health`

## 🧪 Testing the Middleware

### Test 1: Public Endpoint (No Authentication Required)

```bash
curl http://localhost:5000/api/public/info
```

**Expected**: Returns JSON response (no authentication needed)

### Test 2: Protected Endpoint (Authentication Required)

```bash
# Without API key (should fail)
curl http://localhost:5000/api/users

# With valid API key (should succeed)
curl -H "X-API-Key: my-secret-api-key-12345" http://localhost:5000/api/users
```

**Expected**: 
- Without key: 401 Unauthorized
- With key: 200 OK with user list

### Test 3: Exception Handling

```bash
curl -H "X-API-Key: my-secret-api-key-12345" http://localhost:5000/api/users/error
```

**Expected**: JSON error response with exception details

### Test 4: Response Headers

```bash
curl -I -H "X-API-Key: my-secret-api-key-12345" http://localhost:5000/api/users
```

**Expected**: `X-Response-Time-ms` header in response

### Test 5: Check Logs

Watch the console output to see:
- Request logging messages
- Authentication attempts
- Exception logs

## 💡 Key Concepts

### 1. RequestDelegate

`RequestDelegate` is a delegate (function pointer) that represents the next middleware:

```csharp
public delegate Task RequestDelegate(HttpContext context);
```

When you call `await _next(context)`, you're invoking the next middleware in the chain.

### 2. HttpContext

`HttpContext` contains everything about the current HTTP request and response:

- **Request**: `context.Request` - HTTP request details
  - `Method`: GET, POST, etc.
  - `Path`: URL path
  - `Headers`: Request headers
  - `Body`: Request body stream
  - `QueryString`: Query parameters

- **Response**: `context.Response` - HTTP response details
  - `StatusCode`: HTTP status code (200, 404, 500, etc.)
  - `Headers`: Response headers
  - `Body`: Response body stream
  - `ContentType`: MIME type

### 3. Short-Circuiting

A middleware can stop the pipeline by NOT calling `_next(context)`:

```csharp
if (unauthorized)
{
    context.Response.StatusCode = 401;
    return;  // Don't call _next() - pipeline stops here
}
await _next(context);  // Only called if authorized
```

### 4. Terminal Middleware

Terminal middleware never calls `_next()`. Examples:
- Static file middleware (serves files and stops)
- Authentication middleware (blocks unauthorized requests)

### 5. Middleware Registration Methods

- **`UseMiddleware<T>()`**: Register a middleware class
- **`Use()`**: Register inline middleware (lambda function)
- **`Map()`**: Branch the pipeline based on path
- **`Run()`**: Terminal middleware (never calls next)

### 6. Built-in Middleware

ASP.NET Core includes many built-in middleware:

- **`UseRouting()`**: Route matching
- **`UseAuthentication()`**: User authentication
- **`UseAuthorization()`**: Authorization checks
- **`UseStaticFiles()`**: Serve static files
- **`UseHttpsRedirection()`**: Redirect HTTP to HTTPS
- **`UseCors()`**: Cross-origin resource sharing

## 📝 Best Practices

1. **Exception handling first**: Register exception handling middleware first
2. **Order matters**: Register middleware in the order you want them to execute
3. **Performance**: Middleware runs for every request - keep it fast
4. **Logging**: Use `ILogger` for logging (dependency injection)
5. **Async**: Always use `async/await` for I/O operations
6. **Short-circuit early**: Return early if you can (e.g., authentication failures)

## 🔍 Common Patterns

### Pattern 1: Logging Middleware
```csharp
// Log before and after
_logger.LogInformation("Request started");
await _next(context);
_logger.LogInformation("Request completed");
```

### Pattern 2: Authentication Middleware
```csharp
if (!IsAuthenticated(context))
{
    context.Response.StatusCode = 401;
    return;  // Stop pipeline
}
await _next(context);
```

### Pattern 3: Response Modification
```csharp
var originalStream = context.Response.Body;
using var newStream = new MemoryStream();
context.Response.Body = newStream;
await _next(context);
// Modify newStream, then copy to originalStream
```

## 🎓 Learning Path

1. **Start here**: Read `Program.cs` to understand middleware registration
2. **Simple example**: Study `RequestTimingMiddleware` (simplest)
3. **Conditional logic**: Study `AuthenticationMiddleware` (short-circuiting)
4. **Error handling**: Study `ExceptionHandlingMiddleware` (try-catch)
5. **Advanced**: Study `ResponseModificationMiddleware` (stream manipulation)

## 📚 Additional Resources

- [Official ASP.NET Core Middleware Documentation](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/middleware/)
- [Middleware Order](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/middleware/#middleware-order)
- [Writing Custom Middleware](https://docs.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write)

---

**Happy Learning! 🚀**

