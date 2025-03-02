using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using NuGet.Common;
using NuGet.Protocol.Plugins;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly EventMasterDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || user.IsDeleted)
                return BadRequest("Invalid email");

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (result.Succeeded)
            {
                var token = _tokenService.GenerateToken(user);
                SetJwtCookie(token);
                return Ok("Successful login!");
            }

            return Unauthorized("Invalid credentials.");
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            //return BadRequest(string.Join(";", _roleManager.Roles.Select(x => x.ToString()).ToList()));
            registerDto.Role = registerDto.Role.Trim();
            registerDto.Username = registerDto.Username.Trim();
            registerDto.Email = registerDto.Email.Trim();
            registerDto.Password = registerDto.Password.Trim();

            if (!await _roleManager.RoleExistsAsync(registerDto.Role))
            {
                return BadRequest($"Invalid role: {registerDto.Role}");
            }

            if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
            {
                return BadRequest("Email is already in use");
            }

            if (registerDto.Username.Contains("  "))
            {
                return BadRequest("Username cannot contain consecutive spaces.");
            }

            var user = new User
            {
                UserName = registerDto.Username.Trim(),
                Email = registerDto.Email.Trim()
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
            {
                var userProfile = new TwoFA
                {
                    UserId = user.Id
                };
                _userManager.AddToRoleAsync(user, registerDto.Role).Wait();
                _context.TwoFAs.Add(userProfile);

                var billing = new Billing
                {
                    UserId = user.Id,
                    Name = user.UserName
                };
                _context.Billings.Add(billing);

                await _context.SaveChangesAsync();

                var token = _tokenService.GenerateToken(user);
                SetJwtCookie(token);
                return Ok("Successful registration!");
            }

            return BadRequest(result.Errors);
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt");
            return Ok("Logged out successfully");
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var token = Request.Cookies["jwt"];
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized("No token provided");
            }

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("Invalid token");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return Unauthorized("User not found");
            }

            var newToken = _tokenService.GenerateToken(user);

            SetJwtCookie(newToken);

            return Ok("Token refreshed");
        }

        private void SetJwtCookie(string token)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // For HTTPS
                SameSite = SameSiteMode.Strict, // Protect against CSRF
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtConfig:ExpiryInMinutes"]))
            };

            Response.Cookies.Append("jwt", token, cookieOptions);
        }


    }

    // DTOs (Data Transfer Objects)
    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class RegisterDto
    {
        public string Username { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Role { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 6)]
        public string Password { get; set; }
    }
}
