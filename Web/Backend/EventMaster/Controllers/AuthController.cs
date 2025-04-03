using Azure.Core;
using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Email.Services;
using EventMaster.ExternalLogin;
using EventMaster.Models;
using EventMaster.TwoFaAuth;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.DotNet.Scaffolding.Shared;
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
using static EventMaster.Email.Services.EmailService;

namespace EventMaster.Controllers
{
    /// <summary>
    /// Controller responsible for authentication and authorization operations.
    /// Handles user registration, login, logout, password reset, email confirmation, 
    /// two-factor authentication, and external login providers.
    /// </summary>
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
        private readonly IEmailService _emailService;
        private readonly TwoFactorAuthService _twoFactorAuthService;
        private readonly IExternalLoginService _externalLoginService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger,
            IEmailService emailService,
            TwoFactorAuthService twoFactorAuthService,
            IExternalLoginService externalLoginService,
            IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _logger = logger;
            _emailService = emailService;
            _twoFactorAuthService = twoFactorAuthService;
            _externalLoginService = externalLoginService;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Authenticates a user with email and password.
        /// Handles two-factor authentication if enabled.
        /// </summary>
        /// <param name="loginDto">Login credentials containing email and password.</param>
        /// <returns>Authentication result with access token if successful.</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            //await Logout();
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || user.IsDeleted)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password,
            lockoutOnFailure: true);

            if (result.RequiresTwoFactor)
            {
                return Ok(new
                {
                    Type = "2fa_required",
                    Message = "Two-factor authentication required",
                    UserId = user.Id,
                    RequiresTwoFactor = true
                });
            }
            else if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    Type = "invalid_password",
                    Message = "Invalid password"
                });
            }
            else if (result.IsLockedOut)
            {
                return Unauthorized(new
                {
                    Type = "account_locked",
                    Message = "Account locked. Please try again later."
                });
            }

            if (!user.EmailConfirmed)
            {
                return Unauthorized(new
                {
                    Type = "confirm_email",
                    Message = "Please confirm your email to login"
                });
            }

            bool isTwoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
            if (isTwoFactorEnabled)
            {
                return Ok(new
                {
                    Type = "2fa_required",
                    Message = "Two-factor authentication required",
                    UserId = user.Id,
                    RequiresTwoFactor = true
                });
            }
            else if (result.IsLockedOut)
            {
                return Unauthorized(new
                {
                    Type = "account_locked",
                    Message = "Account locked. Please try again later."
                });
            }

            if (!user.EmailConfirmed)
            {
                return Unauthorized(new
                {
                    Type = "confirm_email",
                    Message = "Please confirm your email to login"
                });
            }

            var userSession = await _tokenService.CreateUserSessionAsync(user);
            var token = _tokenService.GenerateAccessToken(user);
            SetJwtCookie(userSession.RefreshToken, userSession.ExpiresAt);

            return Ok(new
            {
                Type = "login_success_exclamation",
                Message = "Logged in successfully",
                AccessToken = token,
            });
        }

        /// <summary>
        /// Represents the request model for two-factor authentication login.
        /// </summary>
        public class TwoFactorLoginRequest
        {
            public string UserId { get; set; }
            public string TwoFactorCode { get; set; }
        }

        /// <summary>
        /// Completes the login process for users with two-factor authentication.
        /// </summary>
        /// <param name="model">Two-factor authentication data with user ID and verification code.</param>
        /// <returns>Authentication result with access token if successful.</returns>
        [HttpPost("two-factor-login")]
        public async Task<IActionResult> TwoFactorLogin([FromBody] TwoFactorLoginRequest model)
        {
            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                return NotFound(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });
            }

            var isValidCode = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.AuthenticatorTokenProvider,
                model.TwoFactorCode);

            if (!isValidCode)
            {
                var recoveryCodeResult = await _userManager.RedeemTwoFactorRecoveryCodeAsync(
                    user, model.TwoFactorCode);

                if (!recoveryCodeResult.Succeeded)
                {
                    return Unauthorized(new
                    {
                        Type = "invalid_verification_code_2fa",
                        Message = "Invalid verification code"
                    });
                }
            }

            var userSession = await _tokenService.CreateUserSessionAsync(user);
            var token = _tokenService.GenerateAccessToken(user);
            SetJwtCookie(userSession.RefreshToken, userSession.ExpiresAt);

            return Ok(new
            {
                Type = "login_success_exclamation",
                Message = "Logged in successfully",
                AccessToken = token,
            });
        }

        /// <summary>
        /// Registers a new user in the system.
        /// Sends an email confirmation link to the provided email address.
        /// </summary>
        /// <param name="registerDto">Registration data with username, email, password, and role.</param>
        /// <returns>Registration result.</returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            //return BadRequest(string.Join(";", _roleManager.Roles.Select(x => x.ToString()).ToList()));
            registerDto.Role = registerDto.Role.Trim();
            registerDto.Username = registerDto.Username.Trim();
            registerDto.Email = registerDto.Email.Trim();
            registerDto.Password = registerDto.Password.Trim();

            if (string.IsNullOrEmpty(registerDto.Username) || string.IsNullOrEmpty(registerDto.Email) || string.IsNullOrEmpty(registerDto.Password))
            {
                return BadRequest(new
                {
                    Type = "all_fields_required",
                    Message = "Username, email, and password are required"
                });
            }

            registerDto.Language = registerDto.Language.ToLower().Trim();
            List<string> validLangs = ["hu", "en", "de", "it", "cz", "ru", "jp"];
            if (registerDto.Language.Length != 2 || !validLangs.Contains(registerDto.Language))
            {
                return BadRequest(new
                {
                    Type = "invalid_language_code",
                    Message = "Invalid language code"
                });
            }

            if (!await _roleManager.RoleExistsAsync(registerDto.Role) || registerDto.Role == "Admin" || registerDto.Role == "SuperAdmin")
            {
                return BadRequest(new
                {
                    Type = "role_not_exist",
                    Message = "Role does not exist"
                });
            }

            if (await _userManager.FindByEmailAsync(registerDto.Email) != null)
            {
                return BadRequest(new
                {
                    Type = "email_in_use",
                    Message = $"Email is already in use"
                });
            }

            if (registerDto.Username.Contains("  "))
            {
                return BadRequest(new
                {
                    Type = "username_spaces",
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
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                var callbackUrl = Url.Action("ConfirmEmail", "Auth", new { userId = user.Id, token, lang = registerDto.Language }, Request.Scheme);

                await _emailService.SendEmailConfirmation(user.Email, registerDto.Language, callbackUrl);

                var twoFaUser = new TwoFA
                {
                    UserId = user.Id
                };
                user.TwoFA = twoFaUser;

                var billing = new Billing
                {
                    UserId = user.Id,
                    Name = user.UserName
                };
                user.Billing = billing;

                if (registerDto.Role == "Organizer")
                {
                    var organizer = new Organizer
                    {
                        UserId = user.Id
                    };
                    user.Organizer = organizer;
                }

                _userManager.AddToRoleAsync(user, registerDto.Role).Wait();
                await _context.SaveChangesAsync();
                await _userManager.UpdateAsync(user);

                return Ok(new
                {
                    Type = "register_success",
                    Message = "Registered successfully! Please confirm your email to login.",
                });
            }

            return BadRequest(result.Errors);
        }

        /// <summary>
        /// Confirms a user's email address using the token sent via email.
        /// </summary>
        /// <param name="userId">The ID of the user confirming their email.</param>
        /// <param name="token">The email confirmation token.</param>
        /// <param name="lang">The language code for localized responses.</param>
        /// <returns>HTML page confirming successful email verification.</returns>
        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token, string lang)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return BadRequest(new
                {
                    Type = "user_id_token_required",
                    Message = "User ID and token are required"
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new
                {
                    Type = "user_not_found_short",
                    Message = $"User with ID '{userId}' not found."
                });
                
            lang = lang.ToLower().Trim();
            List<string> validLangs = ["hu", "en", "de", "it", "cz", "ru", "jp"];
            if (lang.Length != 2 || !validLangs.Contains(lang))
            {
                return BadRequest(new
                {
                    Type = "invalid_language_code",
                    Message = "Invalid language code"
                });
            }
            
            // Decode the token
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            // Confirm the email
            var result = await _userManager.ConfirmEmailAsync(user, decodedToken);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "email_confirmation_failed",
                    Message = "Error confirming your email. Please try again."
                });

            var dictionary = await _context.Translations.ToListAsync();
            IEnumerable<LangDictionaryDto> translations = dictionary.Select(x => new LangDictionaryDto
            {
                Id = x.Id,
                Key = x.Key,
                Value = lang switch
                {
                    "hu" => x.Hu,
                    "en" => x.En,
                    "de" => x.De,
                    "it" => x.It,
                    "cz" => x.Cz,
                    "ru" => x.Ru,
                    _ => x.Hu
                }
            });

            string successMessage = translations.First(x => x.Key == "registration_success").Value;

            string returnPage = $@"
                <!DOCTYPE html>
                <html lang='hu'>
                <head>
                  <meta charset='UTF-8>
                  <meta http-equiv='X-UA-Compatible' content='IE=edge'>
                  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                  <title>{successMessage[..^1]}</title>
                </head>
                <body style='margin: 0; padding: 0; box-sizing: border-box; width: 100vw; height: 100vh; background-color: #133C55; color: #fff; font-family: Arial; display: flex; flex-direction: column; justify-content: center; align-items: center;'>
                  <h1>{successMessage}</h1>
                  <p>{translations.First(x => x.Key == "close_and_login").Value}</p>
                </body>
                </html>
                ";

            return Content(returnPage, "text/html; charset=utf-8");
        }

        /// <summary>
        /// Verifies a user's phone number.
        /// </summary>
        /// <param name="userId">The ID of the user verifying their phone.</param>
        /// <param name="phoneToken">The phone verification token.</param>
        /// <param name="phoneNumber">The phone number to verify.</param>
        /// <returns>Confirmation of the phone verification.</returns>
        [HttpPost("verify-phone")]
        public async Task<IActionResult> VerifyPhone(string userId, string phoneToken, string phoneNumber)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(phoneToken) || string.IsNullOrEmpty(phoneNumber))
                return BadRequest(new
                {
                    Type = "user_id_token_required",
                    Message = "User ID, phone token, and phone number are required"
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new
                {
                    Type = "user_not_found_short",
                    Message = $"User with ID '{userId}' not found."
                });

            var result = await _userManager.ChangePhoneNumberAsync(user, phoneNumber, phoneToken);

            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "phone_verify_error",
                    Message = "Error verifying your phone number. Please try again."
                });

            return Ok(new
            {
                Type = "phone_verify_success",
                Message = "Thank you for verifying your phone number. You can now login to your account."
            });
        }

        /// <summary>
        /// Initiates the password reset process by sending a reset link to the provided email.
        /// </summary>
        /// <param name="email">The email address associated with the account.</param>
        /// <returns>Confirmation that a password reset link has been sent.</returns>
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest(new
                {
                    Type = "email_required",
                    Message = "Email is required"
                });
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return NotFound(new
                {
                    Type = "user_not_found_short",
                    Message = $"User with email '{email}' not found."
                });
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var callbackUrl = Url.Action("ResetPassword", "Auth", new { email, token }, Request.Scheme);
            await _emailService.SendPasswordReset(email, callbackUrl);
            return Ok(new
            {
                Type = "password_reset_link",
                Message = "Password reset link has been sent to your email."
            });
        }

        /// <summary>
        /// Completes the password reset process using the token sent via email.
        /// </summary>
        /// <param name="email">The email address associated with the account.</param>
        /// <param name="token">The password reset token.</param>
        /// <param name="password">The new password.</param>
        /// <returns>Confirmation of the password reset.</returns>
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(string email, string token, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(password))
                return BadRequest(new
                {
                    Type = "email_token_password_required",
                    Message = "Email, token, and password are required"
                });
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return NotFound(new
                {
                    Type = "user_not_found_short",
                    Message = $"User with email '{email}' not found."
                });
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, password);
            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "password_reset_error",
                    Message = "Error resetting your password. Please try again."
                });
            return Ok(new
            {
                Type = "password_reset_success",
                Message = "Password reset successfully. You can now login to your account."
            });
        }

        /// <summary>
        /// Logs out the currently authenticated user by revoking their refresh token.
        /// </summary>
        /// <returns>Confirmation of logout.</returns>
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
                        Type = "unexpected_error",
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
                Type = "logout_success",
                Message = "Logged out successfully"
            });
        }

        /// <summary>
        /// Refreshes an access token using a valid refresh token from cookies.
        /// </summary>
        /// <returns>A new access token if the refresh token is valid.</returns>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var cookies = _httpContextAccessor?.HttpContext?.Request.Cookies;
            string? refreshToken = null;
            if (Request.Cookies.TryGetValue("jwt", out string? jwt))
            {
                refreshToken = jwt;
            }
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new
                {
                    Type = "no_token",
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
                    Type = "token_refresh_success",
                    Message = "Token refreshed successfully",
                    AccessToken = accessToken
                });
            }
            catch (SecurityTokenException ex)
            {
                return Unauthorized(new
                {
                    Type = "invalid_token",
                    Message = $"Invalid token: {ex.Message}"
                });
            }
        }

        #region External Account Login

        /// <summary>
        /// Initiates the external authentication process with providers like Google.
        /// </summary>
        /// <param name="provider">The name of the external authentication provider.</param>
        /// <returns>Redirect to the provider's authentication page.</returns>
        [HttpGet("{provider}-signin")]
        public IActionResult GoogleSignIn(string provider)
        {
            provider = char.ToUpper(provider[0]) + provider.Substring(1);
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(
            provider,
            Url.Action(nameof(ExternalLoginCallback)));

            return Challenge(properties, [provider]);
        }

        /// <summary>
        /// Handles the callback from external authentication providers.
        /// Returns HTML with JavaScript that communicates the result back to the opener window.
        /// </summary>
        /// <returns>HTML with authentication result.</returns>
        [HttpGet("external-login-callback")]
        public async Task<IActionResult> ExternalLoginCallback()
        {
            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'external_login_error',
                                message: 'Error loading external login information'
                        }}, '*');
                        window.close();
                    </script>";

                return Content(html, "text/html");
            }

            // First, check if the external login is linked to an existing account
            var user = await _externalLoginService.FindUserByExternalLoginAsync(info);


            if (user == null)
            {
                // Fall back to the standard ASP.NET Core Identity external login check
                var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

                if (signInResult.Succeeded)
                {
                    user = await _userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
                }
                else
                {
                    // The user doesn't have a linked account and no ASP.NET Core Identity external login
                    var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'external_provider_error',
                                message: 'Error logging in with external provider'
                        }}, '*');
                        window.close();
                    </script>";

                    return Content(html, "text/html");
                }
            }

            if (user != null)
            {
                List<UserExternalLogin> userExternalLogins = await _externalLoginService.GetExternalLoginsAsync(user) as List<UserExternalLogin>;
                if (userExternalLogins == null || !userExternalLogins.Any(ul => ul.LoginProvider == info.LoginProvider))
                {
                    var res1 = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'login_method_removed',
                                message: 'This login method has been removed from the account.'
                        }}, '*');
                        window.close();
                    </script>";

                    return Content(res1, "text/html");
                }

                var userSession = await _tokenService.CreateUserSessionAsync(user);
                var token = _tokenService.GenerateAccessToken(user);
                SetJwtCookie(userSession.RefreshToken, userSession.ExpiresAt);

                var html = $@"
                <script>
                    window.opener.postMessage({{
                            type: 'login_success_exclamation',
                            message: 'Logged in successfully',
                            accessToken: '{token}'
                    }}, '*');
                    window.close();
                </script>";

                return Content(html, "text/html");
            }

            var res = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'external_provider_error',
                                message: 'Error logging in with external provider'
                        }}, '*');
                        window.close();
                    </script>";

            return Content(res, "text/html");
        }

        #endregion

        #region Helper Functions
        /// <summary>
        /// Sets a JWT cookie with the provided token and expiration date.
        /// </summary>
        /// <param name="token">The JWT token to set in the cookie.</param>
        /// <param name="expiration">Expiration date for the cookie.</param>
        private void SetJwtCookie(string token, DateTime expiration)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, // For HTTPS
                SameSite = SameSiteMode.None, // Protect against CSRF
                Expires = expiration,
                Path = "/"
            };

            Response.Cookies.Append("jwt", token, cookieOptions);
        }
        #endregion
    }

    // DTOs (Data Transfer Objects)

    /// <summary>
    /// Represents the request model for user login.
    /// </summary>
    public class LoginDto
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    /// <summary>
    ///     Represents the request model for user registration.
    /// </summary>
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
        public string Language { get; set; } = "en";
    }
}
