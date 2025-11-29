using ETicaret.Models;
using ETicaret.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace ETicaret.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller //ControllerBase i değiştirdim 16.08.25
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager _userManager;

        public UserController(IConfiguration configuration, UserManager userManager)
        {
            _configuration = configuration;
            _userManager = userManager;
        }


        /////yeni ekledim yönlendirme sağlaması için 16.08.25  39a kadar
        [HttpGet("/User/Login")]
        [AllowAnonymous]
        public IActionResult Login()                     // GET: /User/Login
            => View("~/Views/User/Login.cshtml");        // Views/User/Login.cshtml  

        [HttpGet("/User/Register")]
        [AllowAnonymous]
        public IActionResult Register()                  // GET: /User/Register
            => View("~/Views/User/Register.cshtml");     // Views/User/Register.cshtml 


        // Kullanıcı kaydı
        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest registerRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState); // FluentValidation hataları

            var result = _userManager.RegisterUser(registerRequest);

            //if (result)
            //    return Ok("Kullanıcı başarıyla kayıt oldu.");
            //else
            //    return Conflict("Kullanıcı adı veya e-posta zaten kayıtlı.");

            if (result)
            {
                // Return a JSON response with a message
                return Ok(new { message = "Kullanıcı başarıyla kayıt oldu." });
            }
            else
            {
                // Return a JSON response with an error message
                return Conflict(new { message = "Kullanıcı adı veya e-posta zaten kayıtlı." });
            }
        }

        // Kullanıcı girişi
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            var user = _userManager.AuthenticateUser(loginRequest);
            if (user != null)
            {
                string token = GenerateJwtToken(user.Id.ToString(), user.Username);
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role ?? "user")
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                // Rolü de dön!
                return Ok(new { token, role = user.Role ?? "user" });
            }
            else
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }
        }

        // Kullanıcı Çıkışı
        [Authorize]
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok(new { message = "Logged out successfully." });
        }

        // Kullanıcı bilgilerini ID ile getir
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = _userManager.GetUserById(id);
            if (user == null)
                return NotFound("User not found.");

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email
            });
        }

        // Token'dan kullanıcıyı bul
        [Authorize]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized("Invalid token.");

            // Null uyarısından kurtulmak için TryParse ile daha güvenli hale getiriyoruz
            if (!int.TryParse(userId, out int parsedUserId))
                return Unauthorized("Token'dan kullanıcı ID'si alınamadı.");

            var user = _userManager.GetUserById(parsedUserId);
            if (user == null)
                return NotFound("User not found.");

            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email
            });
        }


        // Kullanıcı bilgilerini güncelle (email ve opsiyonel şifre)
        [Authorize]
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UpdateUserRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null || int.Parse(userId) != id)
                return Forbid("Bu işlemi yalnızca kendi hesabınızda yapabilirsiniz.");

            var result = _userManager.UpdateUser(id, request);
            if (!result)
                return NotFound("User not found or update failed.");

            return Ok("User updated successfully.");
        }


        // JWT Token üretimi
        private string GenerateJwtToken(string? userId, string? userName)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(userName))
                throw new ArgumentNullException("User ID or User Name cannot be null or empty.");

            // Kullanıcının rolünü veritabanından çekiyoruz
            var user = _userManager.GetUserById(int.Parse(userId));
            if (user == null)
                throw new Exception("User not found.");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role ?? "user") // Rol bilgisi token'a eklendi
            };

            var secretKey = _configuration["Jwt:SecretKey"]
                 ?? throw new InvalidOperationException("Jwt:SecretKey appsettings.json'da tanımlı değil.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
