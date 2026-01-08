using Microsoft.AspNetCore.Mvc;
using MyWebApi.DTOs;
using MyWebApi.Services.Interfaces;

// Define the namespace for this controller class
namespace MyWebApi.Controllers
{
    // Declare the AuthController class that inherits from ControllerBase
    // ControllerBase provides basic MVC controller functionality without view support
    public class AuthController : ControllerBase
    {
        // Declare a private readonly field to store the authentication service instance
        // Using readonly ensures this field can only be set in the constructor
        private readonly IAuthService _authService;

        // Constructor for AuthController that uses dependency injection
        // IAuthService is injected automatically by ASP.NET Core's DI container
        public AuthController(IAuthService authService)
        {
            // Assign the injected authService to the private field
            _authService = authService;
        }

        // Define an HTTP POST endpoint for user registration
        // "register" specifies the route template (appends to controller's base route)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            // Call the RegisterAsync method on the authentication service
            // await ensures the async operation completes before continuing
            await _authService.RegisterAsync(dto);
            // Return HTTP 200 OK status with a success message
            // Ok() creates an ObjectResult with HTTP 200 status code
            return Ok("User registered successfully");
        }

        // Define an HTTP POST endpoint for user login
        // "login" specifies the route template (appends to controller's base route)
        [HttpPost("login")]
        // Async method that returns an IActionResult
        // [FromBody] attribute tells ASP.NET Core to bind JSON/XML request body to dto parameter
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            // Call the LoginAsync method on the authentication service and await the result
            // The result typically contains tokens or user information
            var result = await _authService.LoginAsync(dto);

            // Return HTTP 200 OK status with the login result (e.g., JWT token)
            // The result object will be serialized to JSON by default
            return Ok(result);
        }
    }
}
