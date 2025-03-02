using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [Route("api/client")]
    [ApiController]
    [Authorize(Roles = "Client, SuperAdmin")]
    public class ClientController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly ILogger<UserController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly EventMasterDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly RoleManager<IdentityRole> _roleManager;

        public ClientController(UserManager<User> userManager, ILogger<UserController> logger, IWebHostEnvironment webHostEnvironment, EventMasterDbContext context, ITokenService tokenService, RoleManager<IdentityRole> roleManager)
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
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("The user was not found.");

            var clientProfile = new {
                id = user.Id,
                roles = await _userManager.GetRolesAsync(user),
                isAuthenticated = user.IsAuthenticated,

                data = new {
                    userName = user.UserName,
                    email = user.Email,
                    phoneNumber = user.PhoneNumber,
                    birthDate = user.BirthDate,
                    gender = user.Gender,
                },

                security = new {
                    lastPasswordChange = user.LastPasswordChange,
                    twoFactorEnabled = user.TwoFactorEnabled,
                    twoFA = user.TwoFA,
                },

                billing = user.Billing,
                coupons = user.Coupons,

                otherInfos = new
                {
                    registrated = user.CreatedAt,
                    allSpends = user.Events.SelectMany(e => e.EventServices).Sum(t => t.Price),
                    allEvents = user.Events.Count,
                    eventTypes = user.Events.Select(e => e.EventType).Distinct(),
                    reviewsCount = user.Reviews.Count,
                    messagesCount = user.Chats.SelectMany(c => c.Messages).Count(),
                    chatsCount = user.Chats.Count,
                    favouriteService = user.Events.SelectMany(e => e.EventServices).Select(s => s.Service).GroupBy(s => s.Name).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key,
                    mostExpensiveEvent = user.Events.OrderByDescending(e => e.EventServices.Sum(s => s.Price)).FirstOrDefault(),
                },

            };

            _logger.LogInformation("Client profile requested for user: {0}", user.UserName);
            return Ok(clientProfile);
        }
    }
}
