// Define the namespace for model classes
// Typically "Models" namespace holds domain models/business entities
namespace MyWebApi.Models
{
    // Declare the User class - this represents a user in the business/domain layer
    // This is a domain model, not necessarily identical to database entity
    public class User
    {
        // Define the Id property - unique identifier for the user
        // This will typically map to a primary key in the database
        // Using 'required' keyword (C# 11+) - compiler enforces initialization
        public int Id { get; set; }

        // Define the FullName property with 'required' modifier
        // 'required' means this property must be initialized when creating a User object
        // Compiler will enforce this at compile-time (C# 11+ feature)
        // Example: var user = new User { FullName = "John Doe" }; // Required
        public required string FullName { get; set; }

        // Define the Email property with 'required' modifier
        // Must be initialized when creating a User object
        // Consider adding email format validation elsewhere (DTO or service layer)
        public required string Email { get; set; }

        // Define the PasswordHash property with 'required' modifier
        // Important: This should contain ONLY hashed passwords, never plain text
        // The 'required' ensures a hash is always provided when creating a User
        public required string PasswordHash { get; set; }

        // Define the CreatedAt property to track when the user was created
        // No 'required' modifier - can use default value (DateTime.MinValue)
        // Often initialized to DateTime.UtcNow in constructor or service layer
        public DateTime CreatedAt { get; set; }
    }
}