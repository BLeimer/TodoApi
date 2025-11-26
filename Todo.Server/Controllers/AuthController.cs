using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Todo.Core.Entities.Auth;
using Todo.Core.Entities.Users;
using Todo.Data;

namespace Todo.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(IUserService service, AppDbContext context, IConfiguration config)
        {
            _service = service;
            _context = context;
            _config = config;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Authenticate item)
        {
            item.Email = "leimer@gmail.com";
            item.Password = "Leimer.123";
            var token = await Authentication(item.Email, item.Password);

            if (token == null)
                return Unauthorized("Credenciales incorrectas");

            return Ok(new { token });
        }

        private async Task<string?> Authentication(string email, string password)
        {
            var user = await _context.User
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null) return null;

            var hashedInput = Sha256(password);
            if (hashedInput != user.Password) return null;


            // crear token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("userId", user.Id.ToString()),  // ✔ ID DEL USUARIO
                    new Claim(ClaimTypes.Email, user.Email),                   // ✔ EMAIL
                    new Claim(ClaimTypes.Name, user.Name ?? "User")            // ✔ NOMBRE
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        private string Sha256(string plainText)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(plainText);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

    }
}
