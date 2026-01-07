using Microsoft.EntityFrameworkCore;
using MyWebApi.Database;
using MyWebApi.DTOs;
using MyWebApi.Services.Interfaces;

namespace MyWebApi.Services
{
    public class UserService : IUserService
    {
        private readonly LibraryDbContext _context;
        // Inject DbContext via constructor
        public UserService(LibraryDbContext context)
        {
            _context = context;
        }
        public async Task<List<UserDto>> GetAll()
        {
            try
            {
                // Fetch users from database
                var users = await _context.Users
                    .OrderBy(u => u.Id)
                    .ToListAsync();

                // Map to DTO - do this synchronously
                var userDtos = users.Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    CreatedAt = u.CreatedAt
                }).ToList();

                return userDtos;
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error in GetAll: {ex.Message}");
                throw;
            }
        }
    }
}
