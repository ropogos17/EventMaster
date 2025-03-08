using Azure.Core;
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
using System.Threading.Tasks;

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
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            //await Logout();
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || user.IsDeleted)
                return BadRequest(new
                {
                    Type = "InvalidEmail",
                    Message = "User not found"
                });

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    Type = "InvalidPassword",
                    Message = "Invalid password"
                });
            }

            var userSession = await _tokenService.CreateUserSessionAsync(user);
            var token = _tokenService.GenerateAccessToken(user);
            SetJwtCookie(userSession.RefreshToken, userSession.ExpiresAt);

            return Ok(new
            {
                Type = "Success",
                Message = "Logged in successfully",
                AccessToken = token,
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

            if (!await _roleManager.RoleExistsAsync(registerDto.Role) || registerDto.Role == "Admin" || registerDto.Role == "SuperAdmin")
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
                var twoFaUser = new TwoFA
                {
                    UserId = user.Id
                };
                await _context.Set<TwoFA>().AddAsync(twoFaUser);
                await _context.SaveChangesAsync();
                var twoFaId = _context.Set<TwoFA>().FirstOrDefaultAsync(x => x.UserId == user.Id).Result?.Id;

                var billing = new Billing
                {
                    UserId = user.Id,
                    Name = user.UserName
                };
                await _context.Set<Billing>().AddAsync(billing);
                await _context.SaveChangesAsync();
                var billingId = _context.Set<Billing>().FirstOrDefaultAsync(x => x.UserId == user.Id).Result?.Id;

                if (twoFaId == null || billingId == null)
                {
                    return BadRequest(new
                    {
                        Type = "Error",
                        Message = "An error occurred while creating user"
                    });
                }

                user.TwoFAId = twoFaId.Value;
                user.BillingId = billingId.Value;

                if (registerDto.Role == "Organizer")
                {
                    var organizer = new Organizer
                    {
                        UserId = user.Id
                    };
                    await _context.Set<Organizer>().AddAsync(organizer);
                    await _context.SaveChangesAsync();
                    var organizerId = _context.Set<Organizer>().FirstOrDefaultAsync(x => x.UserId == user.Id).Result?.Id;
                    if (organizerId == null)
                    {
                        return BadRequest(new
                        {
                            Type = "Error",
                            Message = "An error occurred while creating user"
                        });
                    }
                    user.OrganizerId = organizerId.Value;
                }

                _userManager.AddToRoleAsync(user, registerDto.Role).Wait();
                await _context.SaveChangesAsync();
                await _userManager.UpdateAsync(user);

                var newUserSession = await _tokenService.CreateUserSessionAsync(user);
                var token = _tokenService.GenerateAccessToken(user);
                SetJwtCookie(newUserSession.RefreshToken, newUserSession.ExpiresAt);
                return Ok(new
                {
                    Type = "Success",
                    Message = "User registered successfully",
                    AccessToken = token
                });
            }

            return BadRequest(result.Errors);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var refreshToken = Request.Cookies["jwt"];
            if (!string.IsNullOrEmpty(refreshToken))
            {
                try
                {
                    await _tokenService.RevokeUserSession(refreshToken);
                    Response.Cookies.Delete("jwt");
                }
                catch (Exception ex)
                {
                    return BadRequest(new
                    {
                        Type = "Error",
                        ex.Message
                    });
                }
            }

            if (User.Identity == null || User.Identity.IsAuthenticated)
            {
                await _signInManager.SignOutAsync();
            }
            return Ok(new
            {
                Type = "Success",
                Message = "Logged out successfully"
            });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["jwt"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new
                {
                    Type = "TokenError",
                    Message = "No token provided"
                });
            }

            try
            {
                //var newUserSession = await _tokenService.RefreshUserSessionAsync(token);
                //SetJwtCookie(newUserSession.RefreshToken, newUserSession.ExpiresAt);
                var userSession = await _context.Set<UserSession>().Include(us => us.User)
                .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken && x.ExpiresAt > DateTime.Now);
                if (userSession == null)
                    throw new SecurityTokenException("Invalid refresh token");
                var accessToken = _tokenService.GenerateAccessToken(userSession.User);
                return Ok(new
                {
                    Type = "Success",
                    Message = "Token refreshed successfully",
                    AccessToken = accessToken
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

        private void SetJwtCookie(string token, DateTime expiration)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // For HTTPS
                SameSite = SameSiteMode.Strict, // Protect against CSRF
                Expires = expiration
            };

            Response.Cookies.Append("jwt", token, cookieOptions);
        }
        
    }

    // DTOs (Data Transfer Objects)
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class RegisterDto
    {
        [Required]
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
