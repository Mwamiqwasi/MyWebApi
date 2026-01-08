using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyWebApi.Database;
using MyWebApi.Database.Entities;
using MyWebApi.DTOs;
using MyWebApi.Helpers;
using MyWebApi.Services.Interfaces;
using System.Security.Claims;

namespace MyWebApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly JwtTokenHelper _jwtTokenHelper;
        private readonly LibraryDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService(JwtTokenHelper jwtTokenHelper, LibraryDbContext context)
        {
            _context = context;
            _jwtTokenHelper = jwtTokenHelper;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(x => x.Email == dto.Email))
                throw new Exception("Email already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Role = "User"
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<string> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);
            if (user == null)
                throw new Exception("Invalid credentials");

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Invalid credentials");

            return _jwtTokenHelper.GenerateToken(user);
        }
    }
}
