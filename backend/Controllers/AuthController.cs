using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using backend;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] UserDto userDto)
        {
            if (string.IsNullOrEmpty(userDto.Username) || string.IsNullOrEmpty(userDto.Email) || string.IsNullOrEmpty(userDto.Password))
            {
                return BadRequest(new { message = "Username, email, and password are required." });
            }

            if (_context.Users.Any(u => u.Username == userDto.Username))
            {
                return BadRequest(new { message = "Username already exists." });
            }

            if (_context.Users.Any(u => u.Email == userDto.Email))
            {
                return BadRequest(new { message = "Email already exists." });
            }

            var user = new User
            {
                Username = userDto.Username,
                Email = userDto.Email,
                PasswordHash = HashPassword(userDto.Password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return Ok(new { message = "User registered successfully.", token, user = new { user.Id, user.Username, user.Email } });
        }
//this is login endpoint/api
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            if (string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
            {
                return BadRequest(new { message = "Username/Email and password are required." });
            }

            // Try to find user by username OR email
            var user = await _context.Users.FirstOrDefaultAsync(u => 
                u.Username == loginDto.Username || u.Email == loginDto.Username);
                
            if (user == null || !VerifyPassword(loginDto.Password, user.PasswordHash))
            {
                return BadRequest(new { message = "Invalid username/email or password." });
            }

            var token = GenerateJwtToken(user);
            return Ok(new { message = "Login successful.", token, user = new { user.Id, user.Username, user.Email } });
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashedPassword = HashPassword(password);
            return hashedPassword == hash;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();

            return Ok(new { user.Id, user.Username, user.Email, user.CreatedAt });
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateDto)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();

            // Check if username is already taken by another user
            if (!string.IsNullOrEmpty(updateDto.Username) && updateDto.Username != user.Username)
            {
                if (_context.Users.Any(u => u.Username == updateDto.Username && u.Id != userId))
                {
                    return BadRequest(new { message = "Username already exists." });
                }
                user.Username = updateDto.Username;
            }

            // Check if email is already taken by another user
            if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != user.Email)
            {
                if (_context.Users.Any(u => u.Email == updateDto.Email && u.Id != userId))
                {
                    return BadRequest(new { message = "Email already exists." });
                }
                user.Email = updateDto.Email;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Profile updated successfully.", user = new { user.Id, user.Username, user.Email } });
        }

        [HttpDelete("account")]
        public async Task<IActionResult> DeleteAccount()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();

            // Delete all user data (cascade delete will handle related data)
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Account and all associated data deleted successfully." });
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetUserStats()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            // Get Pomodoro statistics
            var pomodoroSessions = await _context.PomodoroSessions
                .Where(p => p.UserId == userId)
                .ToListAsync();

            var totalPomodoros = pomodoroSessions.Count(p => p.CompletedAt.HasValue);
            var totalStudyTime = pomodoroSessions.Sum(p => p.TotalStudyTimeMinutes);
            var totalBreakTime = pomodoroSessions.Sum(p => p.TotalBreakTimeMinutes);
            var totalFocusHours = (totalStudyTime + totalBreakTime) / 60.0;

            // Get Task statistics
            var tasks = await _context.Tasks
                .Where(t => t.UserId == userId)
                .ToListAsync();

            var totalTasks = tasks.Count;
            var completedTasks = tasks.Count(t => t.IsCompleted);
            var completionRate = totalTasks > 0 ? (int)((double)completedTasks / totalTasks * 100) : 0;

            return Ok(new
            {
                totalPomodoros,
                totalFocusHours = Math.Round(totalFocusHours, 1),
                totalTasks,
                completionRate
            });
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdClaim, out var userId) ? userId : null;
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"] ?? "YourSuperSecretKeyHere123!@#");

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Email, user.Email)
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class UserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateProfileDto
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
    }
}
