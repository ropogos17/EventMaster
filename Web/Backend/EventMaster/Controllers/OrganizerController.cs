using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [Route("organizer")]
    [ApiController]
    [Authorize(Roles = "Organizer, SuperAdmin")]
    public class OrganizerController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UserController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly EventMasterDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly RoleManager<IdentityRole> _roleManager;

        public OrganizerController(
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

        [HttpGet("profile")]
        public async Task<IActionResult> GetClientProfile()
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

            // Double check if the user is an organizer
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The organizer was not found."
                });

            bool eventsIsNullOrZero = organizer.Events == null || organizer.Events.Count == 0;
            bool chatsIsNullOrZero = organizer.Chats == null || organizer.Chats.Count == 0;

            var organizerProfile = new
            {
                id = user.Id,
                roles = await _userManager.GetRolesAsync(user),
                isAuthenticated = user.IsAuthenticated,

                data = new
                {
                    userName = user.UserName,
                    email = user.Email,
                    phoneNumber = user.PhoneNumber,
                    organizer.Location,
                    organizer.EventTypes,
                },

                security = new
                {
                    lastPasswordChange = user.LastPasswordChange,
                    twoFactorEnabled = user.TwoFactorEnabled,
                    twoFA = user.TwoFA,
                },

                billing = user.Billing,

                otherInfos = new
                {
                    registrated = user.CreatedAt,
                    allSpends = eventsIsNullOrZero ? null :
                            organizer.Events?.SelectMany(e => e.EventServices).Sum(t => t.Price),
                    allEvents = organizer.Events?.Count ?? 0,
                    eventTypes = eventsIsNullOrZero ? null :
                            organizer.Events?.Select(e => e.EventType).Distinct(),
                    reviewsCount = organizer.Reviews?.Count ?? 0,
                    messagesCount = chatsIsNullOrZero ? (int?)null :
                            organizer.Chats!.SelectMany(c => c.Messages).Count(),
                    chatsCount = organizer.Chats?.Count ?? 0,
                    favouriteService = eventsIsNullOrZero ? null :
                            organizer.Events?.SelectMany(e => e.EventServices).Select(s => s.Service).GroupBy(s => s.Name).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key,
                    mostExpensiveEvent = eventsIsNullOrZero ? null :
                            organizer.Events?.OrderByDescending(e => e.EventServices.Sum(s => s.Price)).FirstOrDefault(),
                },

            };

            _logger.LogInformation("Organizer profile requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "Organizer profile data",
                Organizer = organizerProfile
            });
        }
    }
}
