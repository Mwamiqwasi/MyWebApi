using System.ComponentModel.DataAnnotations;

// Define the namespace for database entity classes
namespace MyWebApi.Database.Entities
{
    // Declare the User class - this represents a User table in the database
    // In Entity Framework, this class maps to a "Users" table
    public class User
    {
        // Apply the Key attribute to specify this property is the primary key
        // Entity Framework will use this as the primary key in the database table
        [Key]
        // Define the Id property - typically auto-incremented in the database
        public int Id { get; set; }

        // Define the FullName property to store the user's full name
        // No validation attributes are applied here, but could add [Required], [MaxLength], etc.
        public string FullName { get; set; }

        // Define the Email property to store the user's email address
        // Could add [EmailAddress] attribute for email format validation
        // Could add [Required] attribute to make this field mandatory
        public string Email { get; set; }

        // Define the PasswordHash property to store the hashed password
        // Important: Never store plain-text passwords - always hash them!
        // This should be a hash (like bcrypt, Argon2, or PBKDF2 output)
        public string PasswordHash { get; set; }

        public string Role { get; set; }

        // Define the CreatedAt property to store when the user was created
        // DateTime type will map to datetime/timestamp in most databases
        // Could initialize this in constructor: public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; }
    }
}
