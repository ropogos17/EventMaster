using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using NuGet.Common;
using NuGet.Protocol.Plugins;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;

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
                return BadRequest(new
                {
                    Type = "InvalidEmail",
                    Message = "User not found"
                });

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (result.Succeeded)
            {
                var token = _tokenService.GenerateToken(user);
                SetJwtCookie(token);
                return Ok(new
                {
                    Type = "Success",
                    Message = "Logged in successfully",
                    User = user,
                    Role = _userManager.GetRolesAsync(user).Result
                });
            }

            return Unauthorized(new
            {
                Type = "InvalidPassword",
                Message = "Invalid password"
            });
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
                return BadRequest(new
                {
                    Type = "InvalidRole",
                    Message = "Role does not exist"
                });
            }

            if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
            {
                return BadRequest(new
                {
                    Type = "EmailError",
                    Message = $"Email is already in use"
                });
            }

            if (registerDto.Username.Contains("  "))
            {
                return BadRequest(new
                {
                    Type = "InvalidUsername",
                    Message = "Username cannot contain consecutive spaces."
                });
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
                return Ok(new
                {
                    Type = "Success",
                    Message = "User registered successfully",
                    User = user,
                    Role = _userManager.GetRolesAsync(user).Result
                });
            }

            return BadRequest(result.Errors);
        }

        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("jwt");
            return Ok(new
            {
                Type = "Success",
                Message = "Logged out successfully"
            });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var token = Request.Cookies["jwt"];
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest(new
                {
                    Type = "TokenError",
                    Message = "No token provided"
                });
            }

            var handler = new JwtSecurityTokenHandler();
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtConfig:Secret"])),
                ValidateIssuer = true,
                ValidIssuer = _configuration["JwtConfig:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["JwtConfig:Audience"],
                ValidateLifetime = false
            };

            try
            {
                var principal = handler.ValidateToken(token, tokenValidationParameters, out var validatedToken);

                var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new
                    {
                        Type = "TokenError",
                        Message = "Missing user ID - Invalid token"
                    });
                }

                // Continue with your user lookup and token refresh
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return Unauthorized(new
                    {
                        Type = "TokenError",
                        Message = "User not found"
                    });
                }

                var newToken = _tokenService.GenerateToken(user);
                SetJwtCookie(newToken);
                return Ok(new
                {
                    Type = "Success",
                    Message = "Token refreshed successfully",
                    User = user,
                    Role = _userManager.GetRolesAsync(user).Result
                });
            }
            catch (SecurityTokenException ex)
            {
                return Unauthorized(new
                {
                    Type = "TokenError",
                    Message = $"Invalid token: {ex.Message}"
                });
            }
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
