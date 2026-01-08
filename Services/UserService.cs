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
        public async Task<PagedResultDto<UserDto>> GetAll(int page, int pageSize)
        {
            try
            {
                var query = _context.Users.AsQueryable();
                // Total records (before pagination)
                var totalCount = await query.CountAsync();
                // Fetch users from database
                // Pagination
                var users = await query
                    .OrderBy(u => u.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserDto
                    {
                        Id = u.Id,
                        FullName = u.FullName,
                        Email = u.Email,
                        CreatedAt = u.CreatedAt
                    })
                    .ToListAsync();

                return new PagedResultDto<UserDto>
                {
                    Items = users,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize
                };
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
