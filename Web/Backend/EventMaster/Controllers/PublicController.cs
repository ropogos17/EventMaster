using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Controllers
{
    /// <summary>
    /// Controller responsible for handling public-facing endpoints that don't require authentication.
    /// Provides access to information about organizers, including profile data and avatars.
    /// Used to display available event organizers to potential clients.
    /// </summary>
    [Route("api")]
    [ApiController]
    public class PublicController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UserController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly EventMasterDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly RoleManager<IdentityRole> _roleManager;

        public PublicController(
            UserManager<User> userManager,
            ILogger<UserController> logger,
            IWebHostEnvironment webHostEnvironment,
            EventMasterDbContext context,
            ITokenService tokenService,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _tokenService = tokenService;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Retrieves a list of all active event organizers with their details.
        /// Includes organizer profiles, ratings, event types, and contact information.
        /// </summary>
        /// <returns>List of organizers with their detailed information.</returns>
        [HttpGet("organizers")]
        public async Task<IActionResult> GetOrganizers()
        {
            var organizers = await _context.Users
                .Include(u => u.Organizer)
                .ThenInclude(o => o.Events)
                .Include(u => u.Organizer)
                .ThenInclude(o => o.EventTypes)
                .Include(u => u.Organizer)
                .ThenInclude(o => o.User)
                .Include(u => u.Organizer)
                .ThenInclude(o => o.Reviews)
                .ThenInclude(r => r.Client)
                .Where(u => u.Organizer != null && u.Organizer.User != null && !u.Organizer.User.IsDeleted)
                .Select(u => u.Organizer).ToListAsync();
            if (organizers == null || organizers.Count == 0)
                return NotFound("No organizers found.");
            return Ok(new
            {
                Type = "organizers_retrieved",
                Message = "Organizers successfully retrieved",
                Organizers = organizers.Select(async o =>
                {
                    var allReviews = _context.Reviews.Where(r => r != null && r.OrganizerId == o!.Id).ToList();
                    var rating = allReviews != null && allReviews.Count > 0 ? allReviews.Average(r => r.Rating) : -1;
                    
                    return new
                    {
                        o!.Id,
                        Rating = rating,
                        UserId = o.User.Id,
                        o.User.UserName,
                        AvatarUrl = o.User.HasAvatar ? Url.Action("GetOrganzierAvatar", "Public", new { organizerId = o.Id }) : null,
                        o.Description,
                        AllEvents = o.Events?.Count,
                        EventTypes = o.EventTypes?.Select(e => e.Name),
                        Contact = new
                        {
                            o.User.Email,
                            o.User.PhoneNumber,
                            o.Location
                        },
                        Reviews = new
                        {
                            rating,
                            Ratings = allReviews?.Select(r => new
                            {
                                r.Id,
                                r.Client?.UserName,
                                RatingValue = r.Rating,
                                r.Comment,
                                r.CreatedAt
                            })
                        }
                    };
                })
            });
        }

        /// <summary>
        /// Retrieves the avatar image for a specific organizer.
        /// Returns the appropriate image file if it exists, or updates the database if the avatar is missing.
        /// </summary>
        /// <param name="organizerId">The ID of the organizer whose avatar is requested.</param>
        /// <returns>The organizer's avatar image file.</returns>
        [HttpGet("organizers/{organizerId}/avatar")]
        public async Task<IActionResult> GetOrganzierAvatar(int organizerId)
        {
            var organizer = _context.Organizers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId)?.Result?.User;
            if (organizer == null || organizer.IsDeleted)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            if (!organizer.HasAvatar)   
                return NotFound(new
                {
                    Type = "organizer_no_avatar",
                    Message = "The organizer has no avatar."
                });

            var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "Avatars");

            var extension = new string[] { ".jpg", ".jpeg", ".png" }.FirstOrDefault(ext => System.IO.File.Exists(Path.Combine(uploadsFolder, organizer.Id + ext)));

            if (extension == null)
            {
                organizer.HasAvatar = false;
                _context.Entry(organizer).State = EntityState.Modified;
                await _userManager.UpdateAsync(organizer);
                return NotFound(new
                {
                    Type = "organizer_avatar_not_found",
                    Message = "The organizer's avatar was not found."
                });
            }
            var filename = organizer.Id + extension;
            var filepath = Path.Combine(uploadsFolder, filename);
            return PhysicalFile(filepath, $"image/{extension[1..]}", organizer.Id);
        }

    }
}
