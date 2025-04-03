using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.ExternalLogin;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using static QRCoder.PayloadGenerator;

namespace EventMaster.Controllers
{
    [ApiController]
    [Route("api/external-login")]
    [Authorize]
    public class AccountLinkingController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IExternalLoginService _externalLoginService;
        private readonly LinkGenerator _linkGenerator;
        private readonly EventMasterDbContext _context;
        private readonly ITokenService _tokenService;

        public AccountLinkingController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IExternalLoginService externalLoginService,
            LinkGenerator linkGenerator,
            EventMasterDbContext context,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _externalLoginService = externalLoginService;
            _linkGenerator = linkGenerator;
            _context = context;
            _tokenService = tokenService;
        }

        // Get all linked accounts for current user
        [HttpGet("linked-accounts")]
        public async Task<IActionResult> GetLinkedAccounts()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found."
                });
            }

            var linkedAccounts = await _externalLoginService.GetExternalLoginsAsync(user);

            return Ok(new
            {
                Type = "linked_accounts_retrieved",
                Message = "Linked accounts retrieved successfully.",
                LinkedAccounts = linkedAccounts.Select(la => new
                {
                    provider = la.LoginProvider,
                    displayName = la.DisplayName,
                    linkedDate = la.LinkedDate
                })
            });
        }

        // Remove a linked account
        [HttpDelete("linked-accounts/{provider}")]
        public async Task<IActionResult> RemoveLinkedAccount(string provider)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found."
                });
            }

            var result = await _externalLoginService.RemoveExternalLoginAsync(user, provider);

            if (!result)
            {
                return BadRequest(new
                {
                    Type = $"{provider.Trim().ToLower()}_remove_error",
                    Message = $"Error removing linked {provider} account."
                });
            }

            var linkResult = await _userManager.RemoveLoginAsync(user, provider, provider);
            if (linkResult.Succeeded)
            {
                return Ok(new
                {
                    Type = "external_remove_success",
                    Message = $"Linked {provider} account removed successfully."
                });
            }

            return BadRequest(new
            {
                Type = $"{provider.Trim().ToLower()}_remove_error",
                Message = $"Error removing linked {provider} account."
            });

        }

        // Initialize the provider linking process
        [AllowAnonymous]
        [HttpGet("link-account/{provider}")]
        public IActionResult InitiateGoogleLinking(string provider)
        {
            var refreshToken = Request.Cookies["jwt"];
            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new
                {
                    Type = "no_token",
                    Message = "No token provided"
                });
            }

            var userSession = _context.Set<UserSession>().Include(us => us.User)
            .FirstOrDefaultAsync(x => x.RefreshToken == refreshToken && x.ExpiresAt > DateTime.Now).Result;
            if (userSession == null)
                return Unauthorized(new
                {
                    Type = "invalid_token",
                    Message = "Invalid token"
                });

            var userId = userSession.UserId;
            if (userId == null)
            {
                return Unauthorized(new
                {
                    Type = "user_id_not_found",
                    Message = "User ID not found."
                });
            }
            var user = _context.Users
                .Include(u => u.UserExternalLogins)
                .FirstOrDefaultAsync(u => u.Id == userId).Result;
            if (user == null || user.IsDeleted)
            {
                return Unauthorized(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found."
                });
            }
            List<string> providers = ["google", "facebook", "microsoft"];
            if (!providers.Contains(provider.ToLower()))
            {
                return BadRequest(new
                {
                    Type = "invalid_provider",
                    Message = "Invalid provider."
                });
            }
            provider = char.ToUpper(provider[0]) + provider.Substring(1);

            if (user.UserExternalLogins.Any(ul => ul.LoginProvider == provider))
            {
                return BadRequest(new
                {
                    Type = $"{provider.Trim().ToLower()}_already_linked",
                    Message = $"{provider} account already linked."
                });
            }

            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, Url.Action(nameof(ExternalLinkCallback), new { userId, provider }), userId);
            //properties.SetString("LinkExternal", "true");
            return Challenge(properties, [provider]);
        }

        // Callback after Google authentication for linking
        [AllowAnonymous]
        [HttpGet("external-callback")]
        public async Task<IActionResult> ExternalLinkCallback(string userId, string provider)
        {
            if (userId == null)
            {
                var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'user_id_not_found',
                                message: 'User ID not found.'
                        }}, '*');
                        window.close();
                    </script>";

                return Content(html, "text/html");
            }
            var user = _context.Users
                .Include(u => u.UserExternalLogins)
                .FirstOrDefaultAsync(u => u.Id == userId).Result;
            if (user == null || user.IsDeleted)
            {
                var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'user_not_found_short',
                                message: 'User not found.'
                        }}, '*');
                        window.close();
                    </script>";

                return Content(html, "text/html");
            }

            var info = await _signInManager.GetExternalLoginInfoAsync(userId);
            if (info == null)
            {
                var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: '{provider.Trim().ToLower()}_retrieve_error',
                                message: 'Error retrieving {provider} account information.'
                        }}, '*');
                        window.close();
                    </script>";

                return Content(html, "text/html");
            }

            var result = await _externalLoginService.LinkExternalLoginAsync(user, info);
            if (!result)
            {
                var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: '{provider.Trim().ToLower()}_linked_another',
                                message: 'This {provider} account is already linked to another user.'
                        }}, '*');
                        window.close();
                    </script>";

                return Content(html, "text/html");
            }

            var linkResult = await _userManager.AddLoginAsync(user, info);
            var externalUserLogins = await _externalLoginService.GetExternalLoginsAsync(user);

            if (!linkResult.Succeeded && linkResult.Errors.Any(e => e.Code == "LoginAlreadyAssociated") && !externalUserLogins.Any(ul => ul.LoginProvider == provider))
            {
                var html = $@"
                    <script>
                        window.opener.postMessage({{
                                type: '{provider.Trim().ToLower()}_link_error',
                                message: 'Error linking {provider} account.'
                        }}, '*');
                        window.close();
                    </script>";

                return Content(html, "text/html");
            }
            var res = $@"
                    <script>
                        window.opener.postMessage({{
                                type: 'external_linked_success',
                                message: '{provider} account linked successfully.'
                        }}, '*');
                        window.close();
                    </script>";

            return Content(res, "text/html");
        }

    }
}