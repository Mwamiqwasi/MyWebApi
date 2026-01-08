using MyWebApi.DTOs;

// Define the namespace for service interfaces
// Following Interface Segregation Principle - clients shouldn't depend on unused interfaces
namespace MyWebApi.Services.Interfaces
{
    // Declare the IAuthService interface
    // Naming convention: "I" prefix for interfaces
    // This defines the contract for authentication services without implementation
    public interface IAuthService
    {
        // Define an asynchronous method for user registration
        // Task return type indicates this is an async method (no result value needed)
        // RegisterDto parameter: Contains user registration data (username, email, password, etc.)
        // Naming convention: "Async" suffix for async methods (not required but recommended)
        Task RegisterAsync(RegisterDto dto);

        // Define an asynchronous method for user login
        // Returns Task<string>: The string typically contains a JWT token or session ID
        // LoginDto parameter: Contains login credentials (email/username and password)
        // Returns: Authentication token (JWT, session token, etc.) on successful login
        Task<string> LoginAsync(LoginDto dto);
    }
}
