using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using SixLabors.ImageSharp;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Tracing;
using System.IO;
using System.Security.Claims;
using static iText.Kernel.Pdf.Colorspace.PdfPattern;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace EventMaster.Controllers
{
    /// <summary>
    /// Controller responsible for authenticated user operations.
    /// Manages user profiles, avatars, billing information, password changes, and account deletion.
    /// Also provides access to common application data like event types and venues.
    /// All endpoints require authentication.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        // File extensions for avatar images
        private readonly string[] AVATAR_EXTENSIONS = [".jpg", ".jpeg", ".png"];
        // Maximum file size for avatar images
        private const int AVATAR_FILE_SIZE_LIMIT = 2 * 1024 * 1024;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<UserController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly EventMasterDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserController(UserManager<User> userManager, SignInManager<User> signInManager, ILogger<UserController> logger, IWebHostEnvironment webHostEnvironment, EventMasterDbContext context, ITokenService tokenService, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _tokenService = tokenService;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Retrieves the profile information for the authenticated user.
        /// Includes personal data, security settings, billing information, organizer details (if applicable), and roles.
        /// </summary>
        /// <returns>Detailed user profile information.</returns>
        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            //return Ok(Request.Headers["Authorization"].ToString());
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            //var userData = await _context.Users.Where(u => u.Id == userId).ToListAsync();
            var user = await _context.Users
                .Include(u => u.Billing)
                .Include(u => u.TwoFA)
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (user.TwoFA == null)
                return BadRequest(new
                {
                    Type = "no_2fa_data",
                    Message = "User has no 2FA data."
                });

            _logger.LogInformation("User profile requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "user_profile_data",
                Message = "User profile data",
                user,
                TwoFA = user.TwoFA == null ? null : new
                {
                    user.TwoFA.MobileApp,
                    user.TwoFA.SmsAuth,
                    user.TwoFA.Authenticator
                },
                OrganizerData = user.Organizer == null ? null : new
                {
                    user.Organizer.Id,
                    user.Organizer.Description,
                    user.Organizer.Location
                },
                Roles = _userManager.GetRolesAsync(user).Result
            });
        }

        /// <summary>
        /// Updates the user's avatar image.
        /// Validates file type, size, and dimensions before saving.
        /// </summary>
        /// <param name="avatar">The avatar image file to upload.</param>
        /// <returns>The saved avatar image file.</returns>
        [HttpPut("avatar")]
        public async Task<IActionResult> UpdateAvatar(IFormFile avatar)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (avatar == null || avatar.Length == 0)
                return BadRequest(new
                {
                    Type = "no_file_uploaded",
                    Message = "No file was uploaded."
                });

            var fileExtension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
                return BadRequest(new
                {
                    Type = "invalid_file_type_image",
                    Message = "Invalid file type. Only JPG, JPEG and PNG files are allowed."
                });

            if (avatar.Length > AVATAR_FILE_SIZE_LIMIT)
                return BadRequest(new
                {
                    Type = "file_too_large",
                    Message = "File size is too large! Maximum file size is 2MB."
                });

            // Check image dimensions
            // The maximum dimensions are 512x512 pixels
            try
            {
                using var stream = new MemoryStream();
                await avatar.CopyToAsync(stream);
                stream.Position = 0;

                using var image = Image.Load(stream);
                if (image.Width > 512 || image.Height > 512)
                    return BadRequest(new
                    {
                        Type = "image_too_large",
                        Message = "Image dimensions are too large! Maximum dimensions are 512x512 pixels."
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while processing image: {0}", ex.Message);
                return StatusCode(500, new
                {
                    Type = "image_processing_error",
                    Message = "Error while processing image."
                });
            }

            string? filePath;
            try
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "Avatars");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = userId + fileExtension;
                filePath = Path.Combine(uploadsFolder, fileName);

                if (user.HasAvatar)
                {
                    var oldFilePath = Path.Combine(uploadsFolder, user.Id);
                    foreach (var ext in AVATAR_EXTENSIONS)
                    {
                        if (System.IO.File.Exists(oldFilePath + ext))
                            System.IO.File.Delete(oldFilePath + ext);
                    }
                }

                using (var stream = new FileStream(filePath!, FileMode.Create))
                {
                    await avatar.CopyToAsync(stream);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while updating user avatar: {0}", ex.Message);
                return StatusCode(500, new
                {
                    Type = "avatar_update_error",
                    Message = "Error while updating user avatar."
                });
            }

            user.HasAvatar = true;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("User avatar updated for user: {0}", user.UserName);
            return PhysicalFile(filePath, $"image/{fileExtension[1..]}", userId);
        }

        /// <summary>
        /// Retrieves the avatar image for the authenticated user.
        /// </summary>
        /// <returns>The user's avatar image file.</returns>
        [HttpGet("avatar")]
        public async Task<IActionResult> GetAvatar()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (!user.HasAvatar)
                return NotFound(new
                {
                    Type = "no_avatar",
                    Message = "The user has no avatar."
                });

            var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "Avatars");
            var extension = AVATAR_EXTENSIONS.FirstOrDefault(ext => System.IO.File.Exists(Path.Combine(uploadsFolder, userId + ext)));
            if (extension == null)
            {
                user.HasAvatar = false;
                await _userManager.UpdateAsync(user);
                return NotFound(new
                {
                    Type = "no_avatar",
                    Message = "The user has no avatar."
                });
            }
            var filename = userId + extension;
            var filepath = Path.Combine(uploadsFolder, filename);
            return PhysicalFile(filepath, $"image/{extension[1..]}", userId);
        }

        /// <summary>
        /// DTO for updating billing information.
        /// </summary>
        public class BillingDto
        {
            public string? Name { get; set; }
            public string? Address { get; set; }
            public string? City { get; set; }
            public string? Country { get; set; }
            public string? Zip { get; set; }
        }

        /// <summary>
        /// Updates the billing information for the authenticated user.
        /// Validates and updates billing name, address, city, country, and zip code.
        /// </summary>
        /// <param name="updateBillingDto">The updated billing information.</param>
        /// <returns>Confirmation of the billing update with the updated details.</returns>
        [HttpPut("billing")]
        public async Task<IActionResult> UpdateClientBilling([FromBody] BillingDto updateBillingDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users.Include(u => u.Billing).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (updateBillingDto == null)
                return BadRequest(new
                {
                    Type = "valid_values_required",
                    Message = "All fields must contain a valid value."
                });

            updateBillingDto!.Name = updateBillingDto?.Name?.Trim();
            updateBillingDto!.Address = updateBillingDto?.Address?.Trim();
            updateBillingDto!.City = updateBillingDto.City?.Trim();
            updateBillingDto!.Country = updateBillingDto?.Country?.Trim();
            updateBillingDto!.Zip = updateBillingDto.Zip?.Trim();

            if ((string.IsNullOrEmpty(updateBillingDto?.Address) && user?.Billing.Address == null) ||
                (string.IsNullOrEmpty(updateBillingDto?.City) && user?.Billing.City == null) ||
                (string.IsNullOrEmpty(updateBillingDto?.Country) && user?.Billing.Country == null) ||
                (string.IsNullOrEmpty(updateBillingDto?.Zip) && user?.Billing.Zip == null))
                return BadRequest(new
                {
                    Type = "valid_values_required",
                    Message = "All fields must contain a valid value."
                });

            if (user.Billing == null)
            {
                user.Billing = new Billing
                {
                    UserId = user.Id,
                };
                _context.Entry(user.Billing).State = EntityState.Added;
            }

            user!.Billing.Name = updateBillingDto!.Name ?? user?.Billing?.Name ?? user!.UserName!;
            user!.Billing.Address = updateBillingDto.Address ?? user?.Billing?.Address;
            user!.Billing.City = updateBillingDto.City ?? user?.Billing?.City;
            user!.Billing.Country = updateBillingDto.Country ?? user?.Billing?.Country;
            user!.Billing.Zip = updateBillingDto.Zip ?? user?.Billing?.Zip;

            _context.Entry(user!.Billing).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Billing updated for user: {0}", user.UserName);
            return Ok(new
            {
                Message = "Billing updated successfully",
                Billing = new
                {
                    user.Billing.Name,
                    user.Billing.Address,
                    user.Billing.City,
                    user.Billing.Country,
                    user.Billing.Zip
                }
            });
        }

        /// <summary>
        /// DTO for updating user password.
        /// </summary>
        public class UpdatePasswordDto
        {
            [Required]
            public string OldPassword { get; set; }
            [Required]
            [MinLength(6)]
            [StringLength(20, MinimumLength = 6)]
            public string NewPassword { get; set; }
        }

        /// <summary>
        /// Changes the password for the authenticated user.
        /// Validates the old password before allowing the change.
        /// </summary>
        /// <param name="updatePasswordDto">The old and new passwords.</param>
        /// <returns>Confirmation of the password change.</returns>
        [HttpPut("change-password")]
        public async Task<IActionResult> UpdateClientPassword([FromBody] UpdatePasswordDto updatePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (updatePasswordDto.OldPassword == updatePasswordDto.NewPassword)
                return BadRequest(new
                {
                    Type = "passwords_cannot_match",
                    Message = "Old password and new password cannot be the same."
                });

            if (!await _userManager.CheckPasswordAsync(user, updatePasswordDto.OldPassword))
                return BadRequest(new
                {
                    Type = "invalid_old_password",
                    Message = "Invalid old password"
                });

            if (updatePasswordDto.NewPassword.Length < 6 || updatePasswordDto.NewPassword.Length > 20)
                return BadRequest(new
                {
                    Type = "password_length",
                    Message = "Password must be between 6 and 20 characters long."
                });

            var result = await _userManager.ChangePasswordAsync(user, updatePasswordDto.OldPassword, updatePasswordDto.NewPassword);
            if (result.Succeeded)
            {
                user.LastPasswordChange = DateTime.Now;
                await _userManager.UpdateAsync(user);
                _logger.LogInformation("User password updated for user: {0}", user.UserName);
                return Ok(new
                {
                    Type = "password_update_success",
                    Message = "Password updated successfully"
                });
            }
            else
            {
                return BadRequest(new
                {
                    Type = "password_update_failed",
                    Message = "Password update failed"
                });
            }
        }

        /// <summary>
        /// Deletes the user's account (soft delete).
        /// Also marks all associated events as deleted.
        /// Prevents deletion if the user has active future events.
        /// </summary>
        /// <returns>Confirmation of account deletion.</returns>
        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteClientProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users.Include(u => u.Organizer).Include(u => u.Events).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (user.Organizer != null && user.Organizer.Events != null)
            {
                if (user.Organizer.Events.Any(e => !e.IsDeleted && e.Date > DateTime.Now && e.IsContractSigned))
                {
                    return BadRequest(new
                    {
                        Type = "active_events",
                        Message = "You have active events. Please cancel them before deleting your profile."
                    });
                }

                foreach (var @event in user.Organizer.Events)
                {
                    @event.IsDeleted = true;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }

            if (user.Events != null)
            {
                if (user.Events.Any(e => !e.IsDeleted && e.Date > DateTime.Now && e.IsContractSigned))
                {
                    return BadRequest(new
                    {
                        Type = "active_events",
                        Message = "You have active events. Please cancel them before deleting your profile."
                    });
                }
                foreach (var @event in user.Events)
                {
                    @event.IsDeleted = true;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }
            await _context.SaveChangesAsync();

            user.IsDeleted = true;
            await _userManager.UpdateAsync(user);
            Response.Cookies.Delete("jwt");

            _logger.LogInformation("User profile deleted for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "user_profile_deleted",
                Message = "User profile deleted successfully"
            });
        }

        /// <summary>
        /// Retrieves all event types in the system with usage statistics.
        /// </summary>
        /// <returns>List of event types with their details and associated event counts.</returns>
        [HttpGet("event-types")]
        public async Task<IActionResult> GetEventTypes()
        {
            var eventTypes = await _context.EventTypes.Include(et => et.Events).ToListAsync();
            if (eventTypes == null || eventTypes.Count == 0)
                return NotFound(new
                {
                    Type = "no_event_types",
                    Message = "No event types found."
                });
            return Ok(new
            {
                Type = "event_types_retrieved",
                Message = "Event types successfully retrieved",
                EventTypes = eventTypes.Select(et => new
                {
                    et.Id,
                    et.Name,
                    EventCount = et.Events != null ? et.Events.Count : 0
                })
            });
        }

        /// <summary>
        /// Retrieves all available venue locations in the system.
        /// </summary>
        /// <returns>List of locations with their details.</returns>
        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations()
        {
            var locations = await _context.Locations.ToListAsync();
            if (locations == null || locations.Count == 0)
                return NotFound(new
                {
                    Type = "no_locations",
                    Message = "No locations found."
                });
            return Ok(new
            {
                Type = "locations_retrieved",
                Message = "Locations successfully retrieved",
                Locations = locations
            });
        }
    }
}
