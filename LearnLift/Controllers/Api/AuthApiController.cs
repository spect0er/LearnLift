using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LearnLift.Data;
using LearnLift.Models;

namespace LearnLift.Controllers.Api
{
    // Unit IV & VI: Cookie-based API Login helper for Postman testing of protected write endpoints
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] ApiLoginDto input)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            string normalized = input.Username.Trim().ToLowerInvariant();
            var user = _context.AppUsers.FirstOrDefault(u => u.Username.ToLower() == normalized && u.IsActive);

            if (user == null || !PasswordHasher.VerifyPassword(input.Password, user.PasswordHash))
            {
                return Unauthorized(new { error = "Invalid username or password." });
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.GivenName, user.DisplayName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal).GetAwaiter().GetResult();

            return Ok(new
            {
                message = "Signed in with Cookie Authentication.",
                username = user.Username,
                displayName = user.DisplayName,
                role = user.Role
            });
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme).GetAwaiter().GetResult();
            return Ok(new { message = "Signed out." });
        }
    }
}
