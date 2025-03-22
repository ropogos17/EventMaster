using EventMaster.Classes;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using QRCoder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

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

    public TwoFactorAuthController(
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        UrlEncoder urlEncoder,
        IConfiguration configuration,
        ILogger<TwoFactorAuthController> logger,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _urlEncoder = urlEncoder;
        _configuration = configuration;
        _logger = logger;
        _tokenService = tokenService;
    }

    [Authorize]
    [HttpGet("setup")]
    public async Task<IActionResult> GetTwoFactorAuthSetup()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("User not found");
        }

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

    [Authorize]
    [HttpPost("verify-setup")]
    public async Task<IActionResult> VerifyAndEnableTwoFactorAuth([FromBody] VerifyTwoFactorCodeRequest request)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("User not found");
        }

        var verificationCode = request.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
        
        // Verify the code entered by the user
        bool isTokenValid = await _userManager.VerifyTwoFactorTokenAsync(
            user, 
            _userManager.Options.Tokens.AuthenticatorTokenProvider, 
            verificationCode);

        if (!isTokenValid)
        {
            return BadRequest("Verification code is invalid");
        }

        // Enable 2FA for the user
        await _userManager.SetTwoFactorEnabledAsync(user, true);
        
        // Generate recovery codes
        var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

        return Ok(new
        {
            Success = true,
            RecoveryCodes = recoveryCodes.ToList()
        });
    }

    [Authorize]
    [HttpGet("recovery-codes")]
    public async Task<IActionResult> GetRecoveryCodes()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("User not found");
        }

        if (!await _userManager.GetTwoFactorEnabledAsync(user))
        {
            return BadRequest("Two-factor authentication is not enabled");
        }

        var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

        return Ok(new
        {
            RecoveryCodes = recoveryCodes.ToList()
        });
    }

    [Authorize]
    [HttpPost("disable")]
    public async Task<IActionResult> DisableTwoFactorAuth()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("User not found");
        }

        var result = await _userManager.SetTwoFactorEnabledAsync(user, false);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok(new
        {
            Success = true,
            Message = "Two-factor authentication has been disabled"
        });
    }



    [HttpPost("verify-login")]
    public async Task<IActionResult> VerifyTwoFactorLogin([FromBody] VerifyTwoFactorLoginRequest request)
    {
        // Find the user
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            return NotFound("User not found");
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
                Type = "Success",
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
                Type = "Success",
                Message = "Logged in successfully",
                AccessToken = token,
                RecoveryCodeUsed = true
            });
        }

        return Unauthorized("Invalid verification code");
    }

    [Authorize]
    [HttpGet("status")]
    public async Task<IActionResult> GetTwoFactorStatus()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound("User not found");
        }

        var isTwoFactorEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        
        return Ok(new
        {
            IsTwoFactorEnabled = isTwoFactorEnabled
        });
    }

    #region Helper Methods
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

    private string GenerateQrCodeUri(string email, string unformattedKey, string appName)
    {
        const string AuthenticatorUriFormat = "otpauth://totp/{0}:{1}?secret={2}&issuer={0}&digits=6";
        return string.Format(
            AuthenticatorUriFormat,
            _urlEncoder.Encode(appName),
            _urlEncoder.Encode(email),
            unformattedKey);
    }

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

public class VerifyTwoFactorCodeRequest
{
    public string Code { get; set; }
}

public class VerifyTwoFactorLoginRequest
{
    public string UserId { get; set; }
    public string Code { get; set; }
    public bool RememberMe { get; set; }
    public bool RememberMachine { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
    public bool RememberMe { get; set; }
}