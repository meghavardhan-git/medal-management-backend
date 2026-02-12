using MedalManagement.Api.Data;
using MedalManagement.Api.Models;
using MedalManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MedalManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly EmailService _emailService;

        public AuthController(
            IConfiguration config,
            AppDbContext db,
            EmailService emailService)
        {
            _config = config;
            _db = db;
            _emailService = emailService;
        }

        // ======================
        // REGISTER
        // ======================
        [HttpPost("register")]
        public IActionResult Register([FromBody] MedalManagement.Api.Models.RegisterRequest request)
        {
            if (_db.Users.Any(u => u.Email == request.Email))
                return BadRequest("Email already exists");

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                Role = "User",
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            return Ok("User registered successfully");
        }

        // ======================
        // LOGIN (JWT)
        // ======================
        [HttpPost("login")]
        public IActionResult Login([FromBody] MedalManagement.Api.Models.LoginRequest request)
        {
            var user = _db.Users.FirstOrDefault(u =>
                u.Email == request.Email &&
                u.Password == request.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.Id.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_config["Jwt:ExpiryMinutes"])
                ),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                name=user.Name
            });
        }

        // ======================
        // FORGOT PASSWORD (SMTP)
        // ======================
        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == request.Email);

            // Do not reveal whether email exists
            if (user == null)
                return Ok("If email exists, reset link sent");

            user.ResetToken = Guid.NewGuid().ToString();
            user.ResetTokenExpiry = DateTime.Now.AddMinutes(30);

            _db.SaveChanges();

            var resetLink =
                $"http://localhost:3000/reset-password?token={user.ResetToken}";

            _emailService.SendEmail(
                user.Email,
                "Reset Your Password",
                $"Click the link to reset your password:\n{resetLink}"
            );

            return Ok("Reset link sent");
        }

        // ======================
        // RESET PASSWORD
        // ======================
        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromBody] MedalManagement.Api.Models.ResetPasswordRequest request)
        {
            var user = _db.Users.FirstOrDefault(u =>
                u.ResetToken == request.Token &&
                u.ResetTokenExpiry > DateTime.Now);

            if (user == null)
                return BadRequest("Invalid or expired token");

            user.Password = request.NewPassword;
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            _db.SaveChanges();

            return Ok("Password reset successful");
        }
    }
}
