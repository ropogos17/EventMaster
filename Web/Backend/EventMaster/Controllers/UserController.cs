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
using System.IO;
using System.Security.Claims;
using static iText.Kernel.Pdf.Colorspace.PdfPattern;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace EventMaster.Controllers
{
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

        [HttpGet("profile")]
        public async Task<IActionResult> GetUserProfile()
        {
            //return Ok(Request.Headers["Authorization"].ToString());
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });

            //var userData = await _context.Users.Where(u => u.Id == userId).ToListAsync();
            var user = await _context.Users.Include(u => u.Billing).Include(u => u.TwoFA).Include(u => u.Organizer).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            _logger.LogInformation("User profile requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "User profile data",
                user,
                OrganizerData = user.Organizer == null ? null : new
                {
                    user.Organizer.Id,
                    user.Organizer.Description,
                    user.Organizer.Location
                },
                Roles = _userManager.GetRolesAsync(user).Result
            });
        }

        [HttpPut("avatar")]
        public async Task<IActionResult> UpdateAvatar(IFormFile avatar)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            if (avatar == null || avatar.Length == 0)
                return BadRequest(new
                {
                    Type = "InvalidFile",
                    Message = "No file was uploaded."
                });

            var fileExtension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
            if (fileExtension != ".jpg" && fileExtension != ".jpeg" && fileExtension != ".png")
                return BadRequest(new
                {
                    Type = "InvalidFileExtension",
                    Message = "Invalid file type. Only JPG, JPEG and PNG files are allowed."
                });

            if (avatar.Length > AVATAR_FILE_SIZE_LIMIT)
                return BadRequest(new
                {
                    Type = "InvalidFileSize",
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
                        Type = "InvalidImage",
                        Message = "Image dimensions are too large! Maximum dimensions are 512x512 pixels."
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while processing image: {0}", ex.Message);
                return StatusCode(500, new
                {
                    Type = "InternalServerError",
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
                    Type = "InternalServerError",
                    Message = "Error while updating user avatar."
                });
            }

            user.HasAvatar = true;
            await _userManager.UpdateAsync(user);

            _logger.LogInformation("User avatar updated for user: {0}", user.UserName);
            return PhysicalFile(filePath, $"image/{fileExtension[1..]}", userId);
        }

        [HttpGet("avatar")]
        public async Task<IActionResult> GetAvatar()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            if (!user.HasAvatar)
                return NotFound(new
                {
                    Type = "NotFound",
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
                    Type = "NotFound",
                    Message = "The user has no avatar."
                });
            }
            var filename = userId + extension;
            var filepath = Path.Combine(uploadsFolder, filename);
            return PhysicalFile(filepath, $"image/{extension[1..]}", userId);
        }

        public class BillingDto
        {
            public string? Name { get; set; }
            public string? Address { get; set; }
            public string? City { get; set; }
            public string? Country { get; set; }
            public string? Zip { get; set; }
        }

        [HttpPut("billing")]
        public async Task<IActionResult> UpdateClientBilling([FromBody] BillingDto updateBillingDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });

            var user = await _context.Users.Include(u => u.Billing).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            if (updateBillingDto == null)
                return BadRequest(new
                {
                    Type = "InvalidBilling",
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
                    Type = "InvalidBilling",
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

        public class UpdatePasswordDto
        {
            [Required]
            public string OldPassword { get; set; }
            [Required]
            [MinLength(6)]
            [StringLength(20, MinimumLength = 6)]
            public string NewPassword { get; set; }
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> UpdateClientPassword([FromBody] UpdatePasswordDto updatePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            if (updatePasswordDto.OldPassword == updatePasswordDto.NewPassword)
                return BadRequest(new
                {
                    Type = "SamePasswords",
                    Message = "Old password and new password cannot be the same."
                });

            if (!await _userManager.CheckPasswordAsync(user, updatePasswordDto.OldPassword))
                return BadRequest(new
                {
                    Type = "InvalidOldPassword",
                    Message = "Invalid old password"
                });

            if (updatePasswordDto.NewPassword.Length < 6 || updatePasswordDto.NewPassword.Length > 20)
                return BadRequest(new
                {
                    Type = "InvalidPasswords",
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
                    Type = "Success",
                    Message = "Password updated successfully"
                });
            }
            else
            {
                return BadRequest(new
                {
                    Type = "PasswordUpdateFailed",
                    Message = "Password update failed"
                });
            }
        }

        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteClientProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });

            var user = await _context.Users.Include(u => u.Organizer).Include(u => u.Events).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });

            if (user.Organizer != null && user.Organizer.Events != null)
            {
                if (user.Organizer.Events.Any(e => !e.IsDeleted && e.Date > DateTime.Now && e.IsContractSigned))
                {
                    return BadRequest(new
                    {
                        Type = "ActiveEvents",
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
                        Type = "ActiveEvents",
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
                Type = "Success",
                Message = "User profile deleted successfully"
            });
        }

        [HttpGet("event-types")]
        public async Task<IActionResult> GetEventTypes()
        {
            var eventTypes = await _context.EventTypes.ToListAsync();
            if (eventTypes == null || eventTypes.Count == 0)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "No event types found."
                });
            return Ok(new
            {
                Type = "Success",
                Message = "Event types successfully retrieved",
                EventTypes = eventTypes
            });
        }

        [HttpGet("locations")]
        public async Task<IActionResult> GetLocations()
        {
            var locations = await _context.Locations.ToListAsync();
            if (locations == null || locations.Count == 0)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "No locations found."
                });
            return Ok(new
            {
                Type = "Success",
                Message = "Locations successfully retrieved",
                Locations = locations
            });
        }

        [HttpGet("events/{eventId}/generate-pdf")]
        public async Task<IActionResult> GenerateEventPdf(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _context.Users.Include(u => u.Organizer).FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .ThenInclude(u => u.Billing)
                .Include(e => e.Location)
                .Include(e => e.Organizer)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(es => es.Service)
                .Include(e => e.EventServices)
                .ThenInclude(es => es.EventState)
                .FirstOrDefaultAsync(e => e.Id == eventId);
            if (@event == null || @event.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The event was not found."
                });
            if (@event.ClientId != userId && @event.OrganizerId != user.OrganizerId)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "You are not authorized to generate a PDF for this event."
                });
            var pdfPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "PDFs");
            var pdfFileName = "Event-" + eventId + ".pdf";

            // Generate PDF
            var invoiceGenerator = new InvoiceGenerator();
            var pdf = invoiceGenerator.GenerateInvoice(new()
            {
                ClientId = userId
            });
            if (pdf == null)
                return StatusCode(500, new
                {
                    Type = "InternalServerError",
                    Message = "Error while generating PDF."
                });
            if (!Directory.Exists(pdfPath))
                Directory.CreateDirectory(pdfPath);
            System.IO.File.WriteAllBytes(Path.Combine(pdfPath, pdfFileName), pdf);
            return PhysicalFile(Path.Combine(pdfPath, pdfFileName), "application/pdf", pdfFileName);
        }
    }
}
