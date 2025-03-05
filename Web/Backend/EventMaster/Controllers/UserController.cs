using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using System.IO;
using System.Security.Claims;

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
        private readonly ILogger<UserController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public UserController(UserManager<User> userManager, ILogger<UserController> logger, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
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
            var user = await _userManager.FindByIdAsync(userId);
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
                User = user,
                Role = _userManager.GetRolesAsync(user).Result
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
                    Type = "InvalidFile",
                    Message = "Invalid file type. Only JPG, JPEG and PNG files are allowed."
                });

            if (avatar.Length > AVATAR_FILE_SIZE_LIMIT)
                return BadRequest(new
                {
                    Type = "InvalidFile",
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
                var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads", "Avatars");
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

            var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads", "Avatars");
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

    }
}
