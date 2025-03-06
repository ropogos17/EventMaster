using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateClientProfile([FromBody] (string? UserName, string? Email, string? PhoneNumber,
            string? Description, string? Location, string[]? EventTypes) updateOrganizerDto)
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

            user.UserName = updateOrganizerDto.UserName?.Trim() ?? user.UserName;
            user.Email = updateOrganizerDto.Email?.Trim() ?? user.Email;
            user.PhoneNumber = updateOrganizerDto.PhoneNumber?.Trim() ?? user.PhoneNumber;
            organizer.Description = updateOrganizerDto.Description?.Trim() ?? organizer.Description;
            organizer.Location = updateOrganizerDto.Location?.Trim() ?? organizer.Location;
            if (updateOrganizerDto.EventTypes != null)
            {
                organizer.EventTypes.Clear();
                foreach (var eventType in updateOrganizerDto.EventTypes)
                {
                    var eventTypeEntity = await _context.EventTypes.FindAsync(eventType?.Trim());
                    if (eventTypeEntity != null)
                        organizer.EventTypes.Add(eventTypeEntity);
                }
            }
            _context.Entry(organizer).State = EntityState.Modified;
            await _context.SaveChangesAsync();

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

        [HttpGet("events")]
        public async Task<IActionResult> GetOrganizerEvents()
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

            if (organizer.Events == null || organizer.Events.Count == 0)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The organizer has no events."
                });

            if (organizer.Events.Any(e => !e.IsContractSigned && e.OrganizerId != null || e.IsContractSigned && e.OrganizerId == null))
                return UnprocessableEntity(new
                {
                    Type = "UnprocessableEntity",
                    Message = "The organizer has events with invalid contract status. Check database."
                });

            var allOrganizerEvents = await _context.Events
                .Where(e => !e.IsDeleted && ((e.OrganizerId == organizerId && e.IsContractSigned) || (organizer.EventTypes != null && organizer.EventTypes.Select(x => x.Id).Contains(e.EventType.Id) && e.OrganizerId == null && !e.IsContractSigned)))
                .ToListAsync();

            var events = new
            {
                PendingEvents = allOrganizerEvents.Where(e => !e.IsContractSigned && e.OrganizerId == null).Select(e => new
                {
                    e.Id,
                    e.Name,
                    EventType = e.EventType?.Name,
                    ClientName = e.Client.UserName,
                    e.Description,
                    e.CreatedAt,
                    Services = e.EventServices?.Select(s => new
                    {
                        s.Id,
                        s.Service.Name,
                        s.IsCoupon
                    }),
                    e.Date,
                    e.PreferredCity,
                    e.PreferredCapacity,
                }),
                SignedEvents = allOrganizerEvents.Where(e => e.IsContractSigned && e.OrganizerId == organizerId).Select(e => new
                {
                    e.Id,
                    e.Name,
                    EventType = e.EventType?.Name,
                    e.Date,
                    ClientName = e.Client.UserName,
                    e.Description,
                    e.CreatedAt,
                    e.IsPaid,
                    e.PayDate,
                    e.RequestedCancelAt,
                    Services = e.EventServices?.Select(s => new
                    {
                        s.Id,
                        s.Service.Name,
                        s.EventState,
                        s.Price,
                        s.IsCoupon,
                        s.IsGift
                    }),
                    e.Location,
                })
            };
            _logger.LogInformation("Organizer events requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "Organizer events data",
                Events = events
            });
        }

        [HttpGet("events/{eventId}")]
        public async Task<IActionResult> GetOrganizerEvent(int eventId)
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
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null || !(@event.OrganizerId == organizerId || organizer.EventTypes != null && organizer.EventTypes.Select(x => x.Id).Contains(@event.EventType.Id)) || @event.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The event was not found."
                });
            _logger.LogInformation("Organizer event requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "Organizer event data",
                Event = new
                {
                    @event.Id,
                    @event.Name,
                    EventType = @event.EventType?.Name,
                    @event.Date,
                    ClientName = @event.Client.UserName,
                    @event.Description,
                    @event.CreatedAt,
                    @event.IsPaid,
                    @event.PayDate,
                    Services = @event.EventServices?.Select(s => new
                    {
                        s.Id,
                        s.Service.Name,
                        s.EventState,
                        s.Price,
                        s.IsCoupon,
                        s.IsGift
                    }),
                    @event.Location,
                }
            });
        }

        [HttpPut("events/{eventId}/pay")]
        public async Task<IActionResult> PayForEvent(int eventId)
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
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted || !@event.IsContractSigned)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The event was not found."
                });
            @event.IsPaid = !@event.IsPaid;
            @event.PayDate = @event.IsPaid ? DateTime.Now : default;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Event paid for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "Event paid successfully",
                Event = new
                {
                    @event.Id,
                    @event.Name,
                    EventType = @event.EventType?.Name,
                    @event.Date,
                    ClientName = @event.Client.UserName,
                    @event.Description,
                    @event.CreatedAt,
                    @event.IsPaid,
                    @event.PayDate,
                    Services = @event.EventServices?.Select(s => new
                    {
                        s.Id,
                        s.Service.Name,
                        s.EventState,
                        s.Price,
                        s.IsCoupon,
                        s.IsGift
                    }),
                    @event.Location,
                }
            });
        }

        [HttpPut("events/{eventId}/change-event-type/{eventTypeId}")]
        public async Task<IActionResult> ChangeEventType(int eventId, string eventTypeId)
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
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted || !@event.IsContractSigned)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The event was not found."
                });
            var eventType = await _context.EventTypes.FindAsync(eventTypeId);
            if (eventType == null)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The event type was not found."
                });
            @event.EventType = eventType;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Event type changed for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "Event type changed successfully",
                Event = new
                {
                    @event.Id,
                    @event.Name,
                    EventType = @event.EventType?.Name,
                    @event.Date,
                    ClientName = @event.Client.UserName,
                    @event.Description,
                    @event.CreatedAt,
                    @event.IsPaid,
                    @event.PayDate,
                    Services = @event.EventServices?.Select(s => new
                    {
                        s.Id,
                        s.Service.Name,
                        s.EventState,
                        s.Price,
                        s.IsCoupon,
                        s.IsGift
                    }),
                }
            });
        }
    }
}
