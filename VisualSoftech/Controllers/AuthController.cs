using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VisualSoftech.Models;

namespace VisualSoftech.Controllers
{
  
    

        [ApiController]
        [Route("api/[controller]")]
        public class AuthController : ControllerBase
        {
            private readonly AppDbContext _db;
            private readonly IConfiguration _cfg;

            public AuthController(AppDbContext db, IConfiguration cfg)
            {
                _db = db;
                _cfg = cfg;
            }

          
            [HttpPost("register")]
            public IActionResult Register([FromBody] User dto)
            {
                if (_db.Users.Any(u => u.Username == dto.Username))
                    return BadRequest(new { message = "Username already exists" });

                var user = new User
                {
                    Username = dto.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash),
                    Role = "User"
                };

                _db.Users.Add(user);
                _db.SaveChanges();

                return Ok(new { message = "Registration successful" });
            }


        [HttpPost("login")]
        public IActionResult Login([FromBody] User dto)
        {
            if (!_db.Users.Any())
            {
                var defaultUser = new User
                {
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    Role = "Admin"
                };
                _db.Users.Add(defaultUser);
                _db.SaveChanges();
            }

            var user = _db.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null)
                return Unauthorized(new { message = "Invalid username or password" });

            bool isValid = BCrypt.Net.BCrypt.Verify(dto.PasswordHash, user.PasswordHash);
            if (!isValid)
                return Unauthorized(new { message = "Invalid username or password" });

            var token = GenerateJwtToken(user);
            return Ok(new
            {
                message = "Login successful",
                token,
                username = user.Username,
                role = user.Role
            });
        }




        private string GenerateJwtToken(User user)
            {
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role ?? "User")
            };

                var token = new JwtSecurityToken(
                    issuer: _cfg["Jwt:Issuer"],
                    audience: _cfg["Jwt:Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_cfg["Jwt:ExpireMinutes"])),
                    signingCredentials: creds
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }
        }
    }


