using Microsoft.AspNetCore.Mvc;

namespace MiddleWare.Controllers;

/// <summary>
/// Example Controller to demonstrate middleware in action.
/// This controller will be protected by the AuthenticationMiddleware.
/// </summary>
[ApiController]  // Indicates this is an API controller (returns JSON, not views)
[Route("api/[controller]")]  // Route template: /api/users
public class UsersController : ControllerBase
{
    // GET: api/users
    // This endpoint requires authentication (X-API-Key header)
    [HttpGet]
    public IActionResult GetUsers()
    {
        // Simulate fetching users from a database
        var users = new[]
        {
            new { Id = 1, Name = "John Doe", Email = "john@example.com" },
            new { Id = 2, Name = "Jane Smith", Email = "jane@example.com" },
            new { Id = 3, Name = "Bob Johnson", Email = "bob@example.com" }
        };

        // Return 200 OK with the users data
        // Ok(): Creates a 200 OK response with the data
        return Ok(users);
    }

    // GET: api/users/{id}
    // This endpoint requires authentication
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        // Simulate finding a user by ID
        if (id == 1)
        {
            return Ok(new { Id = 1, Name = "John Doe", Email = "john@example.com" });
        }

        // Return 404 Not Found if user doesn't exist
        // NotFound(): Creates a 404 Not Found response
        return NotFound(new { Message = $"User with ID {id} not found" });
    }

    // GET: api/users/error
    // This endpoint throws an exception to demonstrate ExceptionHandlingMiddleware
    [HttpGet("error")]
    public IActionResult GetError()
    {
        // This will throw an exception, which will be caught by ExceptionHandlingMiddleware
        throw new Exception("This is a test error to demonstrate exception handling middleware!");
    }

    // GET: api/users/notfound
    // This endpoint throws a KeyNotFoundException to demonstrate different error handling
    [HttpGet("notfound")]
    public IActionResult GetNotFoundError()
    {
        // This will be caught and return a 404 status code
        throw new KeyNotFoundException("Resource not found");
    }
}

