using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

/// <summary>
/// Controller responsible for two-factor authentication operations.
/// Manages the setup, verification, and management of two-factor authentication for users.
/// Provides QR codes for authenticator apps, recovery codes, and verification endpoints.
/// Most endpoints require authentication, except for the verification endpoint used during login.
/// </summary>
[ApiController]
[Route("api/2fa")]
public class TwoFactorAuthController : ControllerBase
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly UrlEncoder _urlEncoder;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TwoFactorAuthController> _logger;
    private readonly ITokenService _tokenService;
    private readonly EventMasterDbContext _context;

    public TwoFactorAuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        UrlEncoder urlEncoder,
        IConfiguration configuration,
        ILogger<TwoFactorAuthController> logger,
        ITokenService tokenService,
        EventMasterDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _urlEncoder = urlEncoder;
        _configuration = configuration;
        _logger = logger;
        _tokenService = tokenService;
        _context = context;
    }

    /// <summary>
    /// Retrieves setup information for two-factor authentication.
    /// Generates a new authenticator key and QR code for the user.
    /// </summary>
    /// <returns>Authentication key, formatted key, and QR code for authenticator app setup.</returns>
    [Authorize]
    [HttpGet("setup")]
    public async Task<IActionResult> GetTwoFactorAuthSetup()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return NotFound(new
            {
                Type = "user_not_found_short",
                Message = "User not found"
            });

        try
        {
            // Reset the authenticator key
            await _userManager.ResetAuthenticatorKeyAsync(user);

            // Get the authenticator key
            var unformattedKey = await _userManager.GetAuthenticatorKeyAsync(user);

            // Format key for display
            var formattedKey = FormatKey(unformattedKey);

            // Generate QR code
            string appName = _configuration["AppName"] ?? "EventMaster";
            var qrCodeUri = GenerateQrCodeUri(user.Email, unformattedKey, appName);
            var qrCodeBase64 = GenerateQrCodeBase64(qrCodeUri);

            return Ok(new
            {
                user.Email,
                AuthenticatorKey = unformattedKey,
                FormattedKey = formattedKey,
                QrCodeUri = qrCodeUri,
                QrCodeBase64 = qrCodeBase64
            });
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

    /// <summary>
    /// Verifies the two-factor authentication setup and enables it for the user.
    /// Validates the verification code from an authenticator app and generates recovery codes.
    /// </summary>
    /// <param name="request">The verification code from the authenticator app.</param>
    /// <returns>Success confirmation and recovery codes if verification is successful.</returns>
    [Authorize]
    [HttpPost("verify-setup")]
    public async Task<IActionResult> VerifyAndEnableTwoFactorAuth([FromBody] VerifyTwoFactorCodeRequest request)
    {
        var user = await _context.Users
            .Include(x => x.TwoFA)
            .FirstOrDefaultAsync(x => x.Id == User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (user == null || user.IsDeleted)
        {
            return NotFound(new
            {
                Type = "user_not_found_short",
                Message = "User not found"
            });
        }

        var verificationCode = request.Code.Replace(" ", string.Empty).Replace("-", string.Empty);

        try
        {
            bool isTokenValid = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.AuthenticatorTokenProvider,
                verificationCode);
            if (!isTokenValid)
                return BadRequest(new
                {
                    Type = "invalid_verification_code_2fa",
                    Message = "Invalid verification code"
                });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Type = "unexpected_error",
                ex.Message
            });
        }

        try
        {
            // Enable 2FA for the user
            await _userManager.SetTwoFactorEnabledAsync(user, true);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Type = "unexpected_error",
                ex.Message
            });
        }

        try
        {
            // Generate recovery codes
            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
            if (recoveryCodes == null)
            {
                return BadRequest(new
                {
                    Type = "recovery_codes_generation_failed",
                    Message = "Failed to generate recovery codes"
                });
            }
            user.TwoFA.Authenticator = true;
            _context.Entry(user.TwoFA).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Success = true,
                RecoveryCodes = recoveryCodes.ToList()
            });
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

    /// <summary>
    /// Generates a new set of recovery codes for the user.
    /// Only works if two-factor authentication is already enabled.
    /// </summary>
    /// <returns>A new set of recovery codes.</returns>
    [Authorize]
    [HttpGet("recovery-codes")]
    public async Task<IActionResult> GetRecoveryCodes()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound(new
            {
                Type = "user_not_found_short",
                Message = "User not found"
            });
        }

        if (!await _userManager.GetTwoFactorEnabledAsync(user))
        {
            return BadRequest(new
            {
                Type = "2fa_not_enabled",
                Message = "Two-factor authentication is not enabled for this user"
            });
        }

        var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

        return Ok(new
        {
            RecoveryCodes = recoveryCodes.ToList()
        });
    }

    /// <summary>
    /// Disables two-factor authentication for the user.
    /// </summary>
    public class DisableTwoFactorAuthRequest
    {
        public string Password { get; set; }
    }

    /// <summary>
    /// Disables two-factor authentication for the user after password verification.
    /// </summary>
    /// <param name="request">Request containing the user's password for verification.</param>
    /// <returns>Confirmation of successful 2FA disablement.</returns>
    [Authorize]
    [HttpPost("disable")]
    public async Task<IActionResult> DisableTwoFactorAuth([FromBody] DisableTwoFactorAuthRequest request)
    {
        var user = await _context.Users
            .Include(x => x.TwoFA)
            .FirstOrDefaultAsync(x => x.Id == User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (user == null || user.IsDeleted)
        {
            return NotFound(new
            {
                Type = "user_not_found_short",
                Message = "User not found"
            });
        }

        if (user.TwoFA == null || !user.TwoFA.Authenticator)
        {
            return BadRequest(new
            {
                Type = "2fa_not_enabled",
                Message = "Two-factor authentication is not enabled for this user"
            });
        }

        if (string.IsNullOrWhiteSpace(request.Password?.Trim()))
        {
            return BadRequest(new
            {
                Type = "password_required",
                Message = "Password is required"
            });
        }

        while (request.Password.Contains("  "))
        {
            request.Password = request.Password.Replace("  ", "");
        }

        var result = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!result)
        {
            return BadRequest(new
            {
                Type = "invalid_password",
                Message = "Invalid password"
            });
        }

        var twoFaResult = await _userManager.SetTwoFactorEnabledAsync(user, false);
        if (!twoFaResult.Succeeded)
        {
            return BadRequest(new
            {
                Type = "unexpected_error",
                Message = twoFaResult.Errors
        });
        }

        user.TwoFA.Authenticator = false;
        _context.Entry(user.TwoFA).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Type = "2fa_disabled",
            Success = true,
            Message = "Two-factor authentication has been disabled"
        });
    }


    /// <summary>
    /// Verifies a two-factor authentication code during login.
    /// Handles both authenticator app codes and recovery codes.
    /// </summary>
    /// <param name="request">The user ID and verification code.</param>
    /// <returns>Authentication result with access token if successful.</returns>
    [HttpPost("verify-login")]
    public async Task<IActionResult> VerifyTwoFactorLogin([FromBody] VerifyTwoFactorLoginRequest request)
    {
        // Find the user
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            return NotFound(new
            {
                Type = "user_not_found_short",
                Message = "User not found"
            });
        }
        var cleanCode = request.Code.Replace(" ", "").Replace("-", "").Trim();

        var isValidToken = await _userManager.VerifyTwoFactorTokenAsync(
            user,
            _userManager.Options.Tokens.AuthenticatorTokenProvider,
            cleanCode);

        if (isValidToken)
        {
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

        // Try recovery code as fallback
        var recoveryResult = await _userManager.RedeemTwoFactorRecoveryCodeAsync(user, cleanCode);
        if (recoveryResult.Succeeded)
        {
            var userSession = await _tokenService.CreateUserSessionAsync(user);
            var token = _tokenService.GenerateAccessToken(user);
            SetJwtCookie(userSession.RefreshToken, userSession.ExpiresAt);

            return Ok(new
            {
                Type = "login_success_exclamation",
                Message = "Logged in successfully",
                AccessToken = token,
                RecoveryCodeUsed = true
            });
        }

        return Unauthorized(new
        {
            Type = "invalid_verification_code",
            Message = "Invalid verification code"
        });
    }

    /// <summary>
    /// Checks if two-factor authentication is enabled for the current user.
    /// </summary>
    /// <returns>The current 2FA status for the user.</returns>
    [Authorize]
    [HttpGet("status")]
    public async Task<IActionResult> GetTwoFactorStatus()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound(new
            {
                Type = "user_not_found_short",
                Message = "User not found"
            });
        }

        var isTwoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);

        return Ok(new
        {
            IsTwoFactorEnabled = isTwoFactorEnabled
        });
    }

    #region Helper Methods
    /// <summary>
    /// Formats the key for display in the QR code.
    /// </summary>
    /// <param name="unformattedKey">Unformatted key from the authenticator app.</param>
    /// <returns>Formatted key string.</returns>
    private string FormatKey(string unformattedKey)
    {
        var result = new StringBuilder();
        int currentPosition = 0;
        while (currentPosition + 4 <= unformattedKey.Length)
        {
            result.Append(unformattedKey.Substring(currentPosition, 4)).Append(" ");
            currentPosition += 4;
        }
        if (currentPosition < unformattedKey.Length)
        {
            result.Append(unformattedKey.Substring(currentPosition));
        }
        return result.ToString().ToLowerInvariant();
    }

    /// <summary>
    /// Generates a URI for the QR code to be used with an authenticator app.
    /// </summary>
    /// <param name="email">The user's email address.</param>
    /// <param name="unformattedKey">The unformatted key for the authenticator app.</param>
    /// <param name="appName">The name of the application.</param>
    /// <returns>Formatted URI for the QR code.</returns>
    private string GenerateQrCodeUri(string email, string unformattedKey, string appName)
    {
        const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";
        return string.Format(
            AuthenticatorUriFormat,
            _urlEncoder.Encode(appName),
            _urlEncoder.Encode(email),
            unformattedKey);
    }

    /// <summary>
    /// Generates a QR code in Base64 format for the given text.
    /// </summary>
    /// <param name="text">The text to encode in the QR code.</param>
    /// <returns>Base64 string of the QR code image.</returns>
    private string GenerateQrCodeBase64(string text)
    {
        using (var qrGenerator = new QRCodeGenerator())
        {
            using (var qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.M))
            {
                using (var pngByteQRCode = new PngByteQRCode(qrCodeData))
                {
                    var pngBytes = pngByteQRCode.GetGraphic(20);
                    return Convert.ToBase64String(pngBytes);
                }
            }
        }
    }

    /// <summary>
    /// Sets the JWT cookie with the specified token and expiration date.
    /// </summary>
    /// <param name="token">The JWT token to set in the cookie.</param>
    /// <param name="expiration">The expiration date of the cookie.</param>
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
    #endregion
}

/// <summary>
///     Request model for verifying the two-factor authentication code.
/// </summary>
public class VerifyTwoFactorCodeRequest
{
    public string Code { get; set; }
}

/// <summary>
///    Request model for verifying the two-factor authentication login.
/// </summary>
public class VerifyTwoFactorLoginRequest
{
    public string UserId { get; set; }
    public string Code { get; set; }
    public bool RememberMe { get; set; }
    public bool RememberMachine { get; set; }
}

/// <summary>
///   Request model for login.
/// </summary>
public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool RememberMe { get; set; }
}