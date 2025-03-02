using EventMaster.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [Route("organizer")]
    [ApiController]
    public class OrganizerController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public OrganizerController(UserManager<User> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet("avatarss")]
        public async Task<IActionResult> GetAvatars()
        {

            var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads", "Avatars");
            
            var filepath = Path.Combine(uploadsFolder, "6280aa6b-e808-4091-83a4-3e8f894d7e5a.png");
            return PhysicalFile(filepath, $"image/png", "6280aa6b-e808-4091-83a4-3e8f894d7e5a");
        }
    }
}
