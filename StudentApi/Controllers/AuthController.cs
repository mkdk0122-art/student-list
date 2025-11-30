using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;
using StudentManagementAPI.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCryptNet = BCrypt.Net.BCrypt;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == registerDto.Email))
                return BadRequest("User already exists.");

            if (string.IsNullOrWhiteSpace(registerDto.Password))
                return BadRequest("Password is required.");

            // Create user
            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = BCryptNet.HashPassword(registerDto.Password),
                Role = registerDto.Role ?? "Student", // Default to Student if not specified
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { message = "User registered successfully" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email && u.IsActive);
            if (user == null)
                return Unauthorized("Invalid credentials");

            if (!BCryptNet.Verify(loginDto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = GenerateJwt(user);

            return Ok(new
            {
                token,
                role = user.Role,
                email = user.Email,
                userId = user.UserId
            });
        }

        [HttpPost("register/staff")]
        public async Task<IActionResult> RegisterStaff([FromBody] RegisterDto registerDto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == registerDto.Email))
                return BadRequest("User already exists.");

            if (string.IsNullOrWhiteSpace(registerDto.Password))
                return BadRequest("Password is required.");

            // Create staff user
            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = BCryptNet.HashPassword(registerDto.Password),
                Role = "Staff", // Force Staff role for this endpoint
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = GenerateJwt(user);

            return Ok(new
            {
                message = "Staff registered successfully",
                token,
                role = user.Role,
                email = user.Email,
                userId = user.UserId
            });
        }

        [HttpPost("register/student")]
        public async Task<IActionResult> RegisterStudent([FromBody] RegisterDto registerDto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == registerDto.Email))
                return BadRequest("User already exists.");

            if (string.IsNullOrWhiteSpace(registerDto.Password))
                return BadRequest("Password is required.");

            // Create student user
            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = BCryptNet.HashPassword(registerDto.Password),
                Role = "Student", // Force Student role for this endpoint
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = GenerateJwt(user);

            return Ok(new
            {
                message = "Student user registered successfully",
                token,
                role = user.Role,
                email = user.Email,
                userId = user.UserId
            });
        }

        private string GenerateJwt(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(4),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}