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
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var clientProfile = new
            {
                id = user.Id,
                roles = await _userManager.GetRolesAsync(user),
                isAuthenticated = user.IsAuthenticated,

                data = new
                {
                    userName = user.UserName,
                    email = user.Email,
                    phoneNumber = user.PhoneNumber,
                    birthDate = user.BirthDate,
                    gender = user.Gender,
                },

                security = new
                {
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

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateClientProfile([FromBody] (string? UserName, string? Email, string? PhoneNumber, DateTime? BirthDate, int? Gender) updateClientDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            user.UserName = updateClientDto.UserName ?? user.UserName;
            user.Email = updateClientDto.Email ?? user.Email;
            user.PhoneNumber = updateClientDto.PhoneNumber ?? user.PhoneNumber;
            user.BirthDate = updateClientDto.BirthDate ?? user.BirthDate;
            user.Gender = updateClientDto.Gender ?? user.Gender;

            await _userManager.UpdateAsync(user);
            _logger.LogInformation("Client profile updated for user: {0}", user.UserName);
            return Ok(new
            {
                Message = "Client profile updated successfully",
                User = new
                {
                    user.UserName,
                    user.Email,
                    user.PhoneNumber,
                    user.BirthDate,
                    user.Gender
                }
            });
        }

        [HttpPut("password")]
        public async Task<IActionResult> UpdateClientPassword([FromBody] (string? OldPassword, string? NewPassword) updatePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            if (updatePasswordDto.OldPassword == null || updatePasswordDto.NewPassword == null)
                return BadRequest("Old password and new password are required.");
            if (updatePasswordDto.OldPassword == updatePasswordDto.NewPassword)
                return BadRequest("Old password and new password cannot be the same.");
            if (updatePasswordDto.NewPassword.Length < 6 && updatePasswordDto.NewPassword.Length > 20)
                return BadRequest("Password must be between 6 and 20 characters.");

            var result = await _userManager.ChangePasswordAsync(user, updatePasswordDto.OldPassword, updatePasswordDto.NewPassword);
            if (result.Succeeded)
            {
                _logger.LogInformation("Client password updated for user: {0}", user.UserName);
                return Ok("Password updated successfully");
            }
            return BadRequest("Password update failed");
        }

        [HttpDelete("profile")]
        public async Task<IActionResult> DeleteClientProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            user.IsDeleted = true;
            await _userManager.UpdateAsync(user);
            Response.Cookies.Delete("jwt");

            _logger.LogInformation("Client profile deleted for user: {0}", user.UserName);
            return Ok("Client profile deleted successfully");
        }

        [HttpPut("billing")]
        public async Task<IActionResult> UpdateClientBilling([FromBody] (string? Name, string? Address, string? City, string? Country, string? Zip) updateBillingDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            updateBillingDto.Name = updateBillingDto.Name?.Trim();
            updateBillingDto.Address = updateBillingDto.Address?.Trim();
            updateBillingDto.City = updateBillingDto.City?.Trim();
            updateBillingDto.Country = updateBillingDto.Country?.Trim();
            updateBillingDto.Zip = updateBillingDto.Zip?.Trim();

            if ((string.IsNullOrEmpty(updateBillingDto.Address) && user.Billing.Address == null) || 
                (string.IsNullOrEmpty(updateBillingDto.City) && user.Billing.City == null) || 
                (string.IsNullOrEmpty(updateBillingDto.Country) && user.Billing.Country == null) || 
                (string.IsNullOrEmpty(updateBillingDto.Zip) && user.Billing.Zip == null))
                return BadRequest("All fields must contain a valid value.");


            user.Billing.Name = updateBillingDto.Name ?? user.Billing.Name;
            user.Billing.Address = updateBillingDto.Address ?? user.Billing.Address;
            user.Billing.City = updateBillingDto.City ?? user.Billing.City;
            user.Billing.Country = updateBillingDto.Country ?? user.Billing.Country;
            user.Billing.Zip = updateBillingDto.Zip ?? user.Billing.Zip;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Client billing updated for user: {0}", user.UserName);
            return Ok(new
            {
                Message = "Client billing updated successfully",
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

        [HttpGet("events")]
        public async Task<IActionResult> GetClientEvents()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var events = user.Events;
            _logger.LogInformation("Client events requested for user: {0}", user.UserName);
            return Ok(events);
        }


    }
    
}