using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HotelBookingApi.Data;
using HotelBookingApi.Models;
using HotelBookingApi.DTOs;
using HotelBookingApi.Services;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenService _tokenService;

        public AuthController(ApplicationDbContext context, ITokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username.ToLower() == dto.Username.ToLower()))
            {
                return BadRequest("Username is already taken.");
            }

            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower()))
            {
                return BadRequest("Email is already registered.");
            }

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                RoleId = 2, // Customer role
                Name = dto.Name,
                Phone = dto.Phone,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Users.AddAsync(user);

            // Log activity
            var activityLog = new UserActivityLog
            {
                User = user,
                Action = "User Registration",
                Timestamp = DateTime.UtcNow,
                Details = $"User {dto.Username} registered successfully."
            };
            await _context.UserActivityLogs.AddAsync(activityLog);

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Registration successful!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username.ToLower() == dto.Username.ToLower());

            if (user == null || !PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            {
                return Unauthorized("Invalid username or password.");
            }

            var token = _tokenService.CreateToken(user);

            // Log activity
            var activityLog = new UserActivityLog
            {
                UserId = user.Id,
                Action = "User Login",
                Timestamp = DateTime.UtcNow,
                Details = $"User {user.Username} logged in successfully."
            };
            await _context.UserActivityLogs.AddAsync(activityLog);
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role.Name,
                Name = user.Name
            });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == dto.Username.ToLower());

            if (user == null)
            {
                return NotFound("User not found.");
            }

            user.PasswordHash = PasswordHasher.HashPassword(dto.NewPassword);
            _context.Users.Update(user);

            // Log activity
            var activityLog = new UserActivityLog
            {
                UserId = user.Id,
                Action = "Password Reset",
                Timestamp = DateTime.UtcNow,
                Details = $"User {user.Username} reset their password."
            };
            await _context.UserActivityLogs.AddAsync(activityLog);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Password reset successful!" });
        }
    }
}
