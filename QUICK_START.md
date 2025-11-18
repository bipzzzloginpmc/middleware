# Quick Start Guide

## 🚀 Getting Started in 3 Steps

### Step 1: Restore and Build
```bash
dotnet restore
dotnet build
```

### Step 2: Run the Application
```bash
dotnet run
```

The application will start on:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`
- Swagger UI: `http://localhost:5000/swagger`

### Step 3: Test the Middleware

#### Test 1: Public Endpoint (No Auth Required)
```bash
curl http://localhost:5000/api/public/info
```

#### Test 2: Protected Endpoint (Auth Required)
```bash
# This will fail (401 Unauthorized)
curl http://localhost:5000/api/users

# This will succeed (200 OK)
curl -H "X-API-Key: my-secret-api-key-12345" http://localhost:5000/api/users
```

#### Test 3: Exception Handling
```bash
curl -H "X-API-Key: my-secret-api-key-12345" http://localhost:5000/api/users/error
```

#### Test 4: Check Response Headers
```bash
curl -I -H "X-API-Key: my-secret-api-key-12345" http://localhost:5000/api/users
```
Look for `X-Response-Time-ms` header in the response.

## 📖 Learning Path

1. **Start with Program.cs** - See how middleware is registered
2. **Read RequestTimingMiddleware.cs** - Simplest example
3. **Read AuthenticationMiddleware.cs** - Learn conditional execution
4. **Read ExceptionHandlingMiddleware.cs** - Learn error handling
5. **Read ResponseModificationMiddleware.cs** - Advanced stream manipulation

## 🔑 API Key

For testing protected endpoints, use:
```
X-API-Key: my-secret-api-key-12345
```

## 📝 Key Files to Study

- `Program.cs` - Middleware registration and pipeline setup
- `Middleware/RequestLoggingMiddleware.cs` - Basic logging
- `Middleware/AuthenticationMiddleware.cs` - Authentication and short-circuiting
- `Middleware/ExceptionHandlingMiddleware.cs` - Global error handling
- `Extensions/MiddlewareExtensions.cs` - Extension methods pattern

## 💡 Tips

- Watch the console output to see middleware logs
- Check response headers to see middleware modifications
- Try removing middleware from Program.cs to see the difference
- Experiment with changing middleware order

Happy Learning! 🎓

