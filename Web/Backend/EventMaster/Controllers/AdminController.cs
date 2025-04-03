using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Email.Services;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    /// <summary>
    /// Controller responsible for administrative operations in the EventMaster application.
    /// Provides endpoints for user management, event type administration, and system configuration.
    /// Access is restricted to users with Admin or SuperAdmin roles only.
    /// </summary>
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin, SuperAdmin")]
    public class AdminController : ControllerBase
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly EventMasterDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AuthController> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailService _emailService;

        public AdminController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger,
            IWebHostEnvironment webHostEnvironment,
            IEmailService emailService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _emailService = emailService;
        }

        /// <summary>
        /// Retrieves all users in the system with their associated data, including roles, coupons and organizer information.
        /// </summary>
        /// <returns>List of all users with their detailed information.</returns>
        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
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

            var users = await _context.Users
                .Include(u => u.Coupons)
                .Include(u => u.Billing)
                .Include(u => u.Organizer)
                .ToListAsync();
            return Ok(new
            {
                Type = "users_fetched",
                Message = "Users fetched successfully",
                Users = users.Select(u => new
                {
                    UserData = u,
                    Avatar = u.HasAvatar ? Url.Action("GetUserAvatar", "Admin", new { userId = u.Id }) : null,
                    u.Coupons,
                    OrganizerData = u.Organizer == null ? null : new
                    {
                        u.Organizer?.Id,
                        u.Organizer?.Location,
                        u.Organizer?.Description,
                    },
                    Roles = _userManager.GetRolesAsync(u).Result
                })
            });
        }

        /// <summary>
        /// Retrieves detailed information about a specific user by their ID.
        /// </summary>
        /// <param name="id">The ID of the user to retrieve.</param>
        /// <returns>Detailed information about the requested user.</returns>
        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetUser(string id)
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

            var returnUser = await _context.Users
                .Include(u => u.Coupons)
                .Include(u => u.Billing)
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });
            return Ok(new
            {
                Type = "user_fetched",
                Message = "User fetched successfully",
                User = new
                {
                    User = returnUser,
                    Avatar = returnUser.HasAvatar ? Url.Action("GetUserAvatar", "Admin", new { userId = returnUser.Id }) : null,
                    returnUser.Coupons,
                    OrganizerData = returnUser.Organizer == null ? null : new
                    {
                        returnUser.Organizer?.Id,
                        returnUser.Organizer?.Location,
                        returnUser.Organizer?.Description,
                    },
                    Roles = _userManager.GetRolesAsync(returnUser).Result
                }
            });
        }

        /// <summary>
        /// Retrieves the avatar image for a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose avatar is requested.</param>
        /// <returns>The user's avatar image file.</returns>
        [HttpGet("user/{userId}/avatar")]
        public async Task<IActionResult> GetUserAvatar(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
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
            var extension = new string[] { ".jpg", ".jpeg", ".png" }.FirstOrDefault(ext => System.IO.File.Exists(Path.Combine(uploadsFolder, user.Id + ext)));
            if (extension == null)
            {
                user.HasAvatar = false;
                _context.Entry(user).State = EntityState.Modified;
                await _userManager.UpdateAsync(user);
                return NotFound(new
                {
                    Type = "no_avatar",
                    Message = "The user has no avatar."
                });
            }
            var image = Path.Combine(uploadsFolder, user.Id + extension);
            return PhysicalFile(image, $"image/{extension[1..]}");
        }

        /// <summary>
        /// Retrieves all events associated with a specific user.
        /// </summary>
        /// <param name="id">The ID of the user whose events are requested.</param>
        /// <returns>List of events organized or attended by the specified user.</returns>
        [HttpGet("user/{id}/events")]
        public async Task<IActionResult> GetUserEvents(string id)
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
            var returnUser = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });
            List<Event> events = [];
            if (returnUser.Organizer != null || returnUser.OrganizerId != null)
            {
                List<Event> organizerEvents = await _context.Events
                    .Include(e => e.Location)
                    .Include(e => e.EventType)
                    .Include(e => e.Organizer)
                    .Include(e => e.Client)
                    .Include(e => e.EventServices)
                    .ThenInclude(es => es.Service)
                    .Where(e => e.OrganizerId == returnUser.OrganizerId)
                    .ToListAsync();
                events.AddRange(organizerEvents ?? []);
            }
            else
            {
                List<Event> userEvents = await _context.Events
                    .Include(e => e.Location)
                    .Include(e => e.EventType)
                    .Include(e => e.Organizer)
                    .Include (e => e.Client)
                    .Include(e => e.EventServices)
                    .ThenInclude(es => es.Service)
                    .Where(e => e.ClientId == id)
                    .ToListAsync();
                events.AddRange(userEvents ?? []);
            }
            return Ok(new
            {
                Type = "user_events_fetched",
                Message = "User events fetched successfully",
                events
            });
        }

        /// <summary>
        /// Marks a user as deleted (soft delete), and also marks all their events as deleted.
        /// Also sends a notification email to the user.
        /// </summary>
        /// <param name="id">The ID of the user to delete.</param>
        /// <returns>Confirmation of the user deletion.</returns>
        [HttpDelete("user/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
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

            var returnUser = await _context.Users
                .Include(u => u.Organizer)
                .ThenInclude(o => o!.Events)
                .Include(u => u.Events)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });

            var userRoles = await _userManager.GetRolesAsync(returnUser);
            if (userRoles.Contains("Organizer") && returnUser.Organizer != null && returnUser.Organizer.Events != null)
            {
                foreach (var @event in returnUser.Organizer.Events)
                {
                    @event.IsDeleted = true;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }

            if (returnUser.Events != null)
            {
                foreach (var @event in returnUser.Events)
                {
                    @event.IsDeleted = true;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }
            await _context.SaveChangesAsync();

            returnUser.IsDeleted = true;
            await _userManager.UpdateAsync(returnUser);

            await _emailService.SendNotificationEmailAsync(returnUser.Email, "Account Deletion", "You have been banned from the platform. If you believe this is a mistake, please contact support.");

            return Ok(new
            {
                Type = "user_deleted",
                Message = "User deleted successfully"
            });
        }

        /// <summary>
        /// Restores a previously deleted user and sends a notification email.
        /// </summary>
        /// <param name="id">The ID of the user to restore.</param>
        /// <returns>Confirmation of the user restoration.</returns>
        [HttpPost("user/{id}/restore")]
        public async Task<IActionResult> RestoreUser(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });
            var returnUser = await _context.Users
                .Include(u => u.Organizer)
                .ThenInclude(o => o!.Events)
                .Include(u => u.Events)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });
            if (!returnUser.IsDeleted)
                return BadRequest(new
                {
                    Type = "user_not_deleted",
                    Message = "User is not deleted"
                });

            returnUser.IsDeleted = false;
            _context.Entry(returnUser).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            await _userManager.UpdateAsync(returnUser);

            await _emailService.SendNotificationEmailAsync(returnUser.Email, "Account Restoration", "Your account has been restored. Welcome back!");

            return Ok(new
            {
                Type = "user_restored",
                Message = "User restored successfully"
            });
        }

        /// <summary>
        /// Retrieves all roles defined in the system.
        /// </summary>
        /// <returns>List of all available roles.</returns>
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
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

            var roles = await _context.Roles.ToListAsync();
            return Ok(new
            {
                Type = "roles_fetched",
                Message = "Roles fetched successfully",
                Roles = roles.Select(r => new
                {
                    r.Id,
                    r.Name
                })
            });
        }

        /// <summary>
        /// Changes the role of a specified user.
        /// SuperAdmin role cannot be assigned by this endpoint.
        /// </summary>
        /// <param name="id">The ID of the user whose role should be changed.</param>
        /// <param name="roleDto">The new role to assign to the user.</param>
        /// <returns>Confirmation of the role change.</returns>
        [HttpPost("user/{id}/change-role")]
        public async Task<IActionResult> ChangeRole(string id, [FromBody] string? roleDto)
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
            var returnUser = await _userManager.FindByIdAsync(id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });
            if (roleDto == null || roleDto == "")
                return BadRequest(new
                {
                    Type = "role_not_found",
                    Message = "Role not found"
                });

            if (roleDto == "SuperAdmin")
            {
                return Unauthorized(new
                {
                    Type = "not_authorized",
                    Message = "You are not authorized to perform this action."
                });
            }
            var role = await _roleManager.FindByNameAsync(roleDto);
            if (role == null)
                return BadRequest(new
                {
                    Type = "role_not_found",
                    Message = "Role not found"
                });
            if (await _userManager.IsInRoleAsync(returnUser, roleDto))
                return BadRequest(new
                {
                    Type = "user_has_role",
                    Message = "User already has this role"
                });
            var currentRoles = await _userManager.GetRolesAsync(returnUser);
            var result = await _userManager.RemoveFromRolesAsync(returnUser, currentRoles);
            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "role_not_found",
                    Message = "Role not found"
                });
            result = await _userManager.AddToRoleAsync(returnUser, roleDto);
            if (!result.Succeeded)
                return BadRequest(new
                {
                    Type = "role_not_found",
                    Message = "Role not found"
                });

            await _emailService.SendNotificationEmailAsync(returnUser.Email, "Role Change", $"Your role has been changed! You are now a(n) {roleDto}.");

            return Ok(new
            {
                Type = "role_change_success",
                Message = "Role changed successfully"
            });
        }

        /// <summary>
        /// Data Transfer Object (DTO) for coupon information.
        /// </summary>
        public class CouponDto
        {
            [Required]
            public string Name { get; set; }
            public int? Value { get; set; }
        }

        /// <summary>
        /// Updates the coupons assigned to a specific user.
        /// </summary>
        /// <param name="id">The ID of the user whose coupons should be updated.</param>
        /// <param name="couponDto">List of coupons to assign to the user.</param>
        /// <returns>Confirmation of the coupon update.</returns>
        [HttpPut("user/{id}/coupons")]
        public async Task<IActionResult> UpdateUserCoupons(string id, [FromBody] List<CouponDto> couponDto)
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

            var returnUser = await _context.Users
                .Include(u => u.Coupons)
                .FirstOrDefaultAsync(u => u.Id == id);
            if (returnUser == null)
                return BadRequest(new
                {
                    Type = "user_not_found_short",
                    Message = "User not found"
                });
            foreach (Coupon coupon in returnUser.Coupons)
            {
                if (!couponDto.Any(c => c.Name == coupon.Name && c.Value == coupon.Value))
                {
                    returnUser.Coupons.Remove(coupon);
                    _context.Set<Coupon>().Remove(coupon);
                }
            }

            if (couponDto != null && couponDto.Count != 0)
            {
                foreach (var coupon in couponDto)
                {
                    if (returnUser.Coupons.Any(c => c.Name == coupon.Name && c.Value == coupon.Value))
                        continue;

                    var newCoupon = new Coupon
                    {
                        Name = coupon.Name,
                        Value = coupon.Value ?? 0,
                        ClientId = userId
                    };
                    returnUser.Coupons.Add(newCoupon);
                    _context.Set<Coupon>().Add(newCoupon);
                }
            }
            _context.Entry(returnUser).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Type = "coupons_updated",
                Message = "Coupons updated successfully"
            });
        }

        /// <summary>
        /// Adds a new event type to the system.
        /// </summary>
        /// <param name="name">The name of the event type to add.</param>
        /// <returns>Confirmation of the event type addition.</returns>
        [HttpPost("event-type/add")]
        public async Task<IActionResult> AddEventType([FromBody] string name)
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
            while (name.Contains("  "))
            {
                name = name.Replace("  ", " ");
            }
            List<EventType> eventTypes = await _context.Set<EventType>().ToListAsync();
            if (eventTypes
                .Any(et => et.Name.ToLower() == name.ToLower()))
                return BadRequest(new
                {
                    Type = "event_type_exists",
                    Message = "Event type already exists"
                });

            var eventType = new EventType
            {
                Name = name
            };
            _context.Set<EventType>().Add(eventType);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "event_type_added",
                Message = "Event type added successfully"
            });
        }

        /// <summary>
        /// Modifies an existing event type.
        /// </summary>
        /// <param name="id">The ID of the event type to modify.</param>
        /// <param name="name">The new name for the event type.</param>
        /// <returns>Confirmation of the event type modification.</returns>
        [HttpPatch("event-type/{id}/modify")]
        public async Task<IActionResult> ModifyEventType(int id, [FromBody] string name)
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
            var eventType = await _context.Set<EventType>().FirstOrDefaultAsync(et => et.Id == id);
            if (eventType == null)
                return BadRequest(new
                {
                    Type = "event_type_not_found",
                    Message = "Event type not found"
                });
            while (name.Contains("  "))
            {
                name = name.Replace("  ", " ");
            }
            List<EventType> eventTypes = await _context.Set<EventType>().ToListAsync();
            if (eventTypes
                .Any(et => et.Name.ToLower() == name.ToLower()))
                return BadRequest(new
                {
                    Type = "event_type_exists",
                    Message = "Event type already exists"
                });
            eventType.Name = name;
            _context.Entry(eventType).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "event_type_modified",
                Message = "Event type modified successfully"
            });
        }

        /// <summary>
        /// Removes an event type from the system.
        /// If the event type is associated with events, a replacement event type must be provided.
        /// </summary>
        /// <param name="id">The ID of the event type to remove.</param>
        /// <param name="replacement">The name of the replacement event type.</param>
        /// <returns>Confirmation of the event type removal.</returns>
        [HttpDelete("event-type/{id}")]
        public async Task<IActionResult> RemoveEventType(int id, [FromBody] string? replacement)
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
            var eventType = await _context.Set<EventType>().FirstOrDefaultAsync(et => et.Id == id);
            if (eventType == null)
                return BadRequest(new
                {
                    Type = "event_type_not_found",
                    Message = "Event type not found"
                });
            var events = await _context.Set<Event>().Where(e => e.EventTypeId == id).ToListAsync();
            if (events.Count > 0)
            {
                List<EventType> eventTypes = await _context.Set<EventType>().ToListAsync();
                if (eventTypes.Count == 1)
                    return BadRequest(new
                    {
                        Type = "only_one_event_type",
                        Message = "Only one event type exists, which is used by events"
                    });
                if (replacement == null || replacement == "")
                    return BadRequest(new
                    {
                        Type = "event_type_has_events",
                        Message = "Event type has events"
                    });
                while (replacement.Contains("  "))
                {
                    replacement = replacement.Replace("  ", " ");
                }
                if (replacement.ToLower() == eventType.Name.ToLower())
                    return BadRequest(new
                    {
                        Type = "replacement_type_same",
                        Message = "Replacement type is the same as the removed type"
                    });
                var replacementType = eventTypes.FirstOrDefault(et => et.Name.ToLower() == replacement.ToLower());
                if (replacementType == null)
                    return BadRequest(new
                    {
                        Type = "replacement_type_not_found",
                        Message = "Replacement type not found"
                    });
                foreach (var @event in events)
                {
                    @event.EventTypeId = replacementType.Id;
                    _context.Entry(@event).State = EntityState.Modified;
                }
            }
            _context.Set<EventType>().Remove(eventType);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "event_type_removed",
                Message = "Event type removed successfully"
            });
        }
    }
}