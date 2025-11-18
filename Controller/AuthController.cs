using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Google.Apis.Auth;
using LearningEnglishAPI.Data;
using LearningEnglishAPI.Models;
using BCrypt.Net;

namespace LearningEnglishAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _context.User.FirstOrDefault(u => u.Email == request.Email);

            if (user == null || string.IsNullOrEmpty(user.PasswordHash) ||
               !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Unauthorized(new { message = "Sai email hoặc mật khẩu" });
            }


            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserId),
                new Claim("role", user.Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                expires = jwtToken.ValidTo,
                user = new
                {
                    userId = user.UserId,
                    fullName = user.FullName,
                    avatar = user.Avatar,
                    email = user.Email,
                    dateOfBirth = user.DateOfBirth,
                    googleId = user.GoogleId,
                    role = user.Role,
                    isLocked = user.IsLocked
                }
            });

        }
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password) || string.IsNullOrEmpty(request.FullName))
            {
                return BadRequest(new { message = "Email, mật khẩu và họ tên không được để trống" });
            }

            var existingUser = _context.User.FirstOrDefault(u => u.Email == request.Email);
            if (existingUser != null)
            {
                return BadRequest(new { message = "Email đã tồn tại" });
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                UserId = Guid.NewGuid().ToString(),
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = hashedPassword,
                Role = "user",
                IsLocked = false,
                Avatar = null,
                DateOfBirth = null,
                GoogleId = null
            };

            _context.User.Add(user);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Đăng ký thành công",
                user = new
                {
                    user.UserId,
                    user.FullName,
                    user.Email,
                    user.Role
                }
            });
        }
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginRequest request)
        {
            if (string.IsNullOrEmpty(request.IdToken))
                return BadRequest(new { message = "Thiếu IdToken" });

            GoogleJsonWebSignature.Payload payload;
            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(request.IdToken);
            }
            catch
            {
                return Unauthorized(new { message = "Token Google không hợp lệ" });
            }

            // Kiểm tra user có trong DB chưa
            var user = _context.User.FirstOrDefault(u => u.Email == payload.Email);
            if (user == null)
            {
                // Nếu chưa có thì tạo mới
                user = new User
                {
                    UserId = Guid.NewGuid().ToString(),
                    FullName = payload.Name,
                    Email = payload.Email,
                    Avatar = payload.Picture,
                    GoogleId = payload.Subject, // ID Google
                    Role = "user",
                    IsLocked = false,
                    PasswordHash = null
                };

                _context.User.Add(user);
                await _context.SaveChangesAsync();
            }

            // Sinh JWT như login thường
            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.UserId),
        new Claim("role", user.Role)
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var jwtToken = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(jwtToken),
                expires = jwtToken.ValidTo,
                user = new
                {
                    userId = user.UserId,
                    fullName = user.FullName,
                    avatar = user.Avatar,
                    email = user.Email,
                    role = user.Role,
                    isLocked = user.IsLocked
                }
            });
        }

    }
}
