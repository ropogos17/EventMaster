using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Email.Services;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.RegularExpressions;
using static EventMaster.Email.Services.EmailService;

namespace EventMaster.Controllers
{
    /// <summary>
    /// Controller responsible for client-specific operations.
    /// Handles client profile management, event creation and management, 
    /// offer acceptance, event reviews, and invoice generation.
    /// Access is restricted to users with Client or SuperAdmin roles.
    /// </summary>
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
        private readonly IEmailService _emailService;

        public ClientController(UserManager<User> userManager, ILogger<UserController> logger, IWebHostEnvironment webHostEnvironment, EventMasterDbContext context, ITokenService tokenService, RoleManager<IdentityRole> roleManager, IEmailService emailService)
        {
            _userManager = userManager;
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
            _tokenService = tokenService;
            _roleManager = roleManager;
            _emailService = emailService;
        }

        /// <summary>
        /// Retrieves the profile information for the authenticated client.
        /// Includes personal data, billing information, coupons, and event statistics.
        /// </summary>
        /// <returns>Detailed client profile information.</returns>
        [HttpGet("profile")]
        public async Task<IActionResult> GetClientProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Billing)
                .Include(u => u.Coupons)
                .Include(u => u.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(u => u.Events)
                .ThenInclude(e => e.EventType)
                .Include(u => u.Reviews)
                .Include(u => u.Chats)
                .ThenInclude(c => c.Messages)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            bool eventsIsNullOrZero = user.Events == null || user.Events.Count == 0;
            bool chatsIsNullOrZero = user.Chats == null || user.Chats.Count == 0;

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
                    allSpends = eventsIsNullOrZero ? null :
                            user.Events?.Where(e => e.IsPaid).SelectMany(e => e.EventServices).Sum(t => t.Price) - user.Events?.Where(e => e.IsPaid).SelectMany(e => e.EventServices).Where(s => s.IsCoupon).Sum(t => t.Price),
                    allEvents = user.Events?.Count ?? 0,
                    eventTypes = eventsIsNullOrZero ? null :
                            user.Events?.Select(e => e.EventType).Distinct(),
                    reviewsCount = user.Reviews?.Count ?? 0,
                    messagesCount = chatsIsNullOrZero ? (int?)null :
                            user.Chats!.SelectMany(c => c.Messages).Count(),
                    chatsCount = user.Chats?.Count ?? 0,
                    favouriteService = eventsIsNullOrZero ? null :
                            user.Events?.SelectMany(e => e.EventServices).Select(s => s.Service).GroupBy(s => s.Name).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key,
                    mostExpensiveEvent = eventsIsNullOrZero ? null :
                            user.Events?.Where(e => e.IsPaid).OrderByDescending(e => e.EventServices.Sum(s => s.Price)).FirstOrDefault(),
                },

            };

            _logger.LogInformation("Client profile requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "client_profile_found",
                Message = "Client profile found",
                Client = clientProfile
            });
        }

        /// <summary>
        /// Updates the profile information of the authenticated client.
        /// </summary>
        public class UpdateClientDto
        {
            public string? UserName { get; set; }
            public string? Email { get; set; }
            public string? PhoneNumber { get; set; }
            public DateTime? BirthDate { get; set; }
            public int? Gender { get; set; }
        }

        /// <summary>
        /// Updates the profile information for the authenticated client.
        /// Validates and updates username, email, phone number, birth date, and gender.
        /// </summary>
        /// <param name="updateClientDto">The updated client profile data.</param>
        /// <returns>Confirmation of the profile update.</returns>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateClientProfile([FromBody] UpdateClientDto updateClientDto)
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
            if (updateClientDto.Email != null && await _userManager.FindByEmailAsync(updateClientDto.Email) != null && user.Id != userId)
                return BadRequest(new { Type = "email_taken", Message = "Email is already taken." });
            if (updateClientDto.UserName != null && await _userManager.FindByNameAsync(updateClientDto.UserName) != null && user.Id != userId)
                return BadRequest(new { Type = "username_taken", Message = "Username is already taken." });
            if (updateClientDto.BirthDate != null && updateClientDto.BirthDate.Value > DateTime.Now && DateTime.Now.Subtract(updateClientDto.BirthDate.Value).TotalDays < 6574)
                return BadRequest(new { Type = "invalid_birth_date", Message = "Invalid birth date. The user must be at least 18 years old." });
            if (updateClientDto.PhoneNumber != null && !Regex.IsMatch(updateClientDto.PhoneNumber, @"^\+[1-9]\d{6,14}$"))
                return BadRequest(new { Type = "invalid_phone_format", Message = "Invalid phone number format." });
            if (updateClientDto.PhoneNumber != null && await _userManager.Users.AnyAsync(u => u.PhoneNumber == updateClientDto.PhoneNumber) && user.Id != userId)
                return BadRequest(new { Type = "phone_taken", Message = "Phone number is already taken." });


            user.UserName = updateClientDto.UserName ?? user.UserName;
            user.Email = updateClientDto.Email ?? user.Email;
            user.PhoneNumber = updateClientDto.PhoneNumber ?? user.PhoneNumber;
            user.BirthDate = updateClientDto.BirthDate ?? user.BirthDate;
            user.Gender = updateClientDto.Gender ?? user.Gender;

            await _userManager.UpdateAsync(user);
            _logger.LogInformation("Client profile updated for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "client_profile_updated",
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

        /// <summary>
        /// Retrieves all events associated with the authenticated client.
        /// Groups events into pending (not yet accepted by organizer) and signed (contract signed).
        /// </summary>
        /// <returns>List of client events with their details.</returns>
        [HttpGet("events")]
        public async Task<IActionResult> GetClientEvents()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(u => u.Events)
                .ThenInclude(e => e.EventType)
                .Include(u => u.Events)
                .ThenInclude(e => e.Organizer)
                .ThenInclude(o => o.User)
                .Include(u => u.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .Include(u => u.Events)
                .ThenInclude(e => e.Location)
                .Include(u => u.Reviews)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            if (user.Events == null || user.Events.Count == 0)
                return NotFound(new
                {
                    Type = "no_user_events",
                    Message = "The user has no events."
                });

            if (user.Events.Any(e => !e.IsContractSigned && e.OrganizerId != null || e.IsContractSigned && e.OrganizerId == null))
                return UnprocessableEntity(new
                {
                    Type = "invalid_event_data",
                    Message = "Invalid event data. Check database."
                });

            var events = new
            {
                PendingEvents = user.Events
                .Where(e => !e.IsContractSigned && e.OrganizerId == null && !e.IsDeleted)
                .Select(@event => new
                {
                    @event.Id,
                    @event.Name,
                    EventType = @event.EventType?.Name,
                    TopData = new
                    {
                        @event.EventType.Name
                    },
                    @event.Description,
                    PlaceAndDate = new
                    {
                        @event.Date,
                        @event.PreferredCity,
                        @event.PreferredCapacity
                    },
                    EventServices = @event.EventServices.Select(x => new
                    {
                        x.Id,
                        x.Service.Name,
                        x.IsCoupon
                    })
                }),
                SignedEvents = user.Events
                .Where(e => e.IsContractSigned && e.OrganizerId != null && !e.IsDeleted)
                .Select(@event => new
                {
                    @event.Id,
                    @event.Name,
                    TopData = new
                    {
                        @event.EventType.Name,
                        @event.Date,
                        Organizer = new
                        {
                            @event.Organizer!.Id,
                            @event.Organizer.User.UserName
                        },
                        AllPrice = @event.EventServices.Sum(s => s.Price) - @event.EventServices.Where(s => s.IsCoupon).Sum(s => s.Price),
                        @event.IsPaid
                    },
                    @event.Description,
                    @event.RequestedCancel,
                    @event.RequestedCancelAt,
                    @event.Location,
                    HasReviewed = user.Reviews.Any(r => r.EventId == @event.Id),
                    EventServices = @event.EventServices.Select(x => new
                    {
                        x.Id,
                        x.Service.Name,
                        x.Price,
                        x.IsCoupon,
                        x.IsGift,
                        x.EventState
                    }),
                    OtherInformation = new
                    {
                        @event.CreatedAt,
                        @event.PayDate,
                        OrganizerPhoneNumber = @event.Organizer.User.PhoneNumber
                    }
                })
            };
            _logger.LogInformation("Client events requested for user: {0}", user.UserName);
            return Ok(events);
        }

        /// <summary>
        /// Retrieves details for a specific event associated with the authenticated client.
        /// </summary>
        /// <param name="eventId">The ID of the event to retrieve.</param>
        /// <returns>Detailed information about the requested event.</returns>
        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetClientEvent(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(u => u.Events)
                .ThenInclude(e => e.EventType)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var @event = user.Events.FirstOrDefault(e => e.Id == eventId && !e.IsDeleted);
            if (@event == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            _logger.LogInformation("Client event requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "event_found",
                Message = "Event found",
                Event = @event
            });
        }

        /// <summary>
        /// Retrieves all coupons available to the authenticated client.
        /// </summary>
        /// <returns>List of client coupons with their details.</returns>
        [HttpGet("coupons")]
        public async Task<IActionResult> GetClientCoupons()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Coupons)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var coupons = user.Coupons.Select(c => new
            {
                c.Id,
                c.Name,
                c.Value
            });
            _logger.LogInformation("Client coupons requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "coupons_found",
                Message = "Coupons found",
                Coupons = coupons
            });
        }

        /// <summary>
        ///     Creates a new event for the authenticated client.
        /// </summary>
        public class NewEventData
        {
            [Required]
            public string EventType { get; set; }
            [Required]
            public string Name { get; set; }
            public string? Description { get; set; }
            [Required]
            public DateTime Date { get; set; }
            public string PreferedCity { get; set; }
            public int PreferedCapacity { get; set; }
            [Required]
            public List<string> Services { get; set; }
            public List<int> CouponIds { get; set; } = [];
        }

        /// <summary>
        /// Creates a new event request for the authenticated client.
        /// Includes event details, service requirements, and applied coupons.
        /// </summary>
        /// <param name="newEventData">Data for creating the new event.</param>
        /// <returns>The newly created event.</returns>
        [HttpPost("event/add")]
        public async Task<IActionResult> AddClientEvent([FromBody] NewEventData newEventData)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Coupons)
                .Include(u => u.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });
            if (newEventData == null)
                return BadRequest(new
                {
                    Type = "invalid_data",
                    Message = "Invalid data. Please provide all required fields."
                });

            if (newEventData.Date <= DateTime.Now)
                return BadRequest(new
                {
                    Type = "future_date",
                    Message = "Date must be in the future."
                });

            if (newEventData.PreferedCapacity <= 0)
                return BadRequest(new
                {
                    Type = "capacity_greater_than_zero",
                    Message = "Capacity must be greater than 0."
                });
            if (newEventData.Services.Count == 0)
                return BadRequest(new
                {
                    Type = "service_required",
                    Message = "At least one service is required."
                });
            if (newEventData.CouponIds.Any(c => user.Coupons.All(coupon => coupon.Id != c)))
                return BadRequest(new
                {
                    Type = "invalid_coupon_id",
                    Message = "Invalid coupon id."
                });
            if (newEventData.CouponIds.Count != newEventData.CouponIds.Distinct().Count())
                return BadRequest(new
                {
                    Type = "duplicate_coupon_id",
                    Message = "Duplicate coupon id."
                });
            newEventData.Services = newEventData.Services.Select(s => s.Trim()).Select(s => char.ToUpper(s[0]) + s[1..].ToLower()).ToList();
            if (newEventData.Services.Select(x => x.ToLower()).Count() != newEventData.Services.Select(x => x.ToLower()).Distinct().Count())
                return BadRequest(new
                {
                    Type = "duplicate_service",
                    Message = "Duplicate service."
                });
            if (newEventData.Services.Any(s => s.Length > 50))
                return BadRequest(new
                {
                    Type = "service_name_length",
                    Message = "Service name must be less than 50 characters."
                });

            newEventData.Name = char.ToUpper(newEventData.Name[0]) + newEventData.Name[1..].ToLower();
            newEventData.Description = newEventData.Description?.Trim();
            newEventData.PreferedCity = char.ToUpper(newEventData.PreferedCity[0]) + newEventData.PreferedCity[1..].ToLower();

            if (string.IsNullOrEmpty(newEventData.Name) || string.IsNullOrEmpty(newEventData.PreferedCity) || newEventData.PreferedCapacity <= 0 || string.IsNullOrEmpty(newEventData.EventType) || newEventData.Services.Count == 0 || newEventData.Date == null)
                return BadRequest(new
                {
                    Type = "invalid_data",
                    Message = "Invalid data. Please provide all required fields."
                });
            var eventNames = user.Events.Select(e => e.Name).ToList();
            if (eventNames.Contains(newEventData.Name))
                return BadRequest(new
                {
                    Type = "event_name_taken",
                    Message = "Event name is already taken."
                });

            var eventTypes = await _context.EventTypes.ToListAsync();
            var eventType = eventTypes.FirstOrDefault(e => e.Name.ToLower() == newEventData.EventType.ToLower());
            if (eventType == null)
            {
                eventType = new EventType
                {
                    Name = newEventData.EventType
                };
                _context.EventTypes.Add(eventType);
                await _context.SaveChangesAsync();
            }

            Event newEvent = new Event
            {
                EventTypeId = eventType.Id,
                Name = newEventData.Name,
                Description = newEventData.Description,
                Date = newEventData.Date,
                PreferredCity = newEventData.PreferedCity,
                PreferredCapacity = newEventData.PreferedCapacity,
                ClientId = user.Id,
                CreatedAt = DateTime.Now,
                EventServices = [],
            };

            // Add place as a service
            Service? placeService = _context.Services.FirstOrDefault(s => s.Name == "place");
            if (placeService == null)
            {
                _context.Services.Add(new Service
                {
                    Name = "place"
                });
                await _context.SaveChangesAsync();
                placeService = _context.Services.FirstOrDefault(s => s.Name == "place");
            }
            if (placeService == null)
                return BadRequest(new
                {
                    Type = "place_service_error",
                    Message = "Error adding place service."
                });
            newEvent.EventServices.Add(new EventService
            {
                Service = placeService
            });

            // Add services
            foreach (var service in newEventData.Services)
            {
                Service? newService = _context.Services.FirstOrDefault(s => s.Name == service);
                if (newService == null)
                {
                    _context.Services.Add(new Service
                    {
                        Name = service
                    });
                    //_context.Entry(user.Billing).State = EntityState.Added;
                    await _context.SaveChangesAsync();
                    newService = _context.Services.FirstOrDefault(s => s.Name == service);
                }

                if (newService == null)
                    return BadRequest(new
                    {
                        Type = "service_error",
                        Message = "Error adding service."
                    });

                newEvent.EventServices.Add(new EventService
                {
                    Service = newService
                });
            }

            foreach (var couponId in newEventData.CouponIds)
            {
                Coupon? coupon = user.Coupons.FirstOrDefault(s => s.Id == couponId);
                if (coupon == null)
                    return BadRequest(new
                    {
                        Type = "invalid_coupon_id",
                        Message = "Invalid coupon id."
                    });

                Service? couponService = _context.Services.FirstOrDefault(s => s.Name == coupon.Name);
                if (couponService == null)
                {
                    _context.Services.Add(new Service
                    {
                        Name = coupon.Name
                    });
                    //_context.Entry(user.Billing).State = EntityState.Added;
                    await _context.SaveChangesAsync();
                    couponService = _context.Services.FirstOrDefault(s => s.Name == coupon.Name);
                }

                if (couponService == null)
                    return BadRequest(new
                    {
                        Type = "coupon_service_error",
                        Message = "Error adding coupon service."
                    });

                newEvent.EventServices.Add(new EventService
                {
                    Service = couponService,
                    Price = coupon.Value,
                    IsCoupon = true
                });
                user.Coupons.Remove(coupon);
                _context.Entry(user).State = EntityState.Modified;
            }

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Client event added for user: {0}", user.UserName);

            return Ok(new
            {
                Type = "client_event_added",
                Message = "Client event added successfully",
                Event = new
                {
                    newEvent.Id,
                    newEvent.Name,
                    newEvent.Description,
                    newEvent.EventType,
                    newEvent.Date,
                    newEvent.PreferredCity,
                    newEvent.PreferredCapacity,
                    EventServices = newEvent.EventServices.Select(x => new
                    {
                        x.Id,
                        x.Service.Name,
                        x.IsCoupon,
                        x.IsGift
                    }),
                    Coupons = newEvent.EventServices?
                    .Where(s => s != null && s.Service != null && s.IsCoupon)
                    .Select(s => s.Service.Name)
                    .ToList() ?? []
                }

            });
        }

        /// <summary>
        /// Retrieves all offers from organizers for a specific event.
        /// </summary>
        /// <param name="eventId">The ID of the event to retrieve offers for.</param>
        /// <returns>List of organizer offers for the specified event.</returns>
        [HttpGet("event/{eventId}/offers")]
        public async Task<IActionResult> GetClientEventOffers(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Events)
                .ThenInclude(e => e.Offers)
                .ThenInclude(o => o.OfferEventServices)
                .ThenInclude(s => s.EventService)
                .Include(u => u.Events)
                .ThenInclude(e => e.Offers)
                .ThenInclude(o => o.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var @event = await _context.Events
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferEventServices)
                .ThenInclude(s => s.EventService)
                .ThenInclude(s => s.Service)
                .Include(e => e.Offers)
                .ThenInclude(o => o.Organizer)
                .ThenInclude(o => o.User)
                .Include(e => e.EventServices)
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferGifts)
                .ThenInclude(g => g.Service)
                .Include(e => e.Offers)
                .ThenInclude(o => o.Location)
                .Include(e => e.Offers)
                .ThenInclude(o => o.Organizer)
                .ThenInclude(o => o.User)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);

            if (@event == null || @event.IsDeleted)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            if (@event.IsContractSigned || @event.OrganizerId != null)
                return UnprocessableEntity(new
                {
                    Type = "contract_signed",
                    Message = "The contract is already signed."
                });
            _logger.LogInformation("Client event offers requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "offers_found",
                Message = "Offers found",
                Offers = @event.Offers.Select(o =>
                {
                    List<OfferGift> OfferGifts = o.OfferGifts?.Where(x => x != null).ToList() ?? [];
                    return new
                    {
                        o.Id,
                        o.EventDate,
                        o.Location,
                        Organizer = new
                        {
                            o.Organizer.Id,
                            o.Organizer.User.UserName,
                            Avatar = o.Organizer.User.HasAvatar ? Url.Action("GetOrganzierAvatar", "Public", new { organizerId = o.Organizer.Id }, Request.Scheme) : null
                        },
                        AllCost = o.OfferEventServices.Sum(s => s.Price) - @event.EventServices.Where(s => s.IsCoupon).Sum(s => s.Price),
                        Services = o.OfferEventServices.Select(s => new
                        {
                            s.Id,
                            s.Price,
                            EventService = new
                            {
                                s.EventService.Id,
                                s.EventService.Service.Name,
                                s.EventService.IsCoupon,
                                s.EventService.IsGift
                            }
                        }),
                        Gifts = o.OfferGifts?.Where(x => x != null)?.Select(g => new
                        {
                            g.Id,
                            g.Service.Name
                        })
                    };
                })
            });
        }

        /// <summary>
        /// Accepts an organizer's offer for a specific event.
        /// Updates the event with the offer details and marks the contract as signed.
        /// </summary>
        /// <param name="eventId">The ID of the event.</param>
        /// <param name="offerId">The ID of the offer to accept.</param>
        /// <returns>Confirmation of the offer acceptance.</returns>
        [HttpPost("event/{eventId}/accept-offer/{offerId}")]
        public async Task<IActionResult> AcceptClientEventOffer(int eventId, int offerId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Events)
                .ThenInclude(e => e.Offers)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var @event = await _context.Events
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferEventServices)
                .Include(e => e.EventServices)
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferGifts)
                .Include(e => e.Offers)
                .ThenInclude(o => o.Organizer)
                .ThenInclude(o => o.User)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            if (@event.IsContractSigned || @event.OrganizerId != null)
                return UnprocessableEntity(new
                {
                    Type = "contract_signed",
                    Message = "The contract is already signed."
                });

            var offer = @event.Offers.FirstOrDefault(o => o.Id == offerId);
            if (offer == null)
                return NotFound(new
                {
                    Type = "offer_not_found",
                    Message = "The offer was not found."
                });

            @event.IsContractSigned = true;
            @event.OrganizerId = offer.OrganizerId;
            @event.LocationId = offer.LocationId;
            @event.Date = offer.EventDate;

            //TODO: Test this
            List<EventService> eventServices = @event.EventServices.ToList();
            foreach (var offerService in offer.OfferEventServices)
            {
                var eventService = eventServices.FirstOrDefault(s => s.Id == offerService.EventServiceId);
                if (eventService == null)
                    return UnprocessableEntity(new
                    {
                        Type = "offer_service_not_found",
                        Message = "The offer service is not found."
                    });
                eventServices[eventServices.IndexOf(eventService)].Price = offerService.Price;
                eventServices[eventServices.IndexOf(eventService)].EventState = new();
            }
            eventServices.AddRange(offer.OfferGifts.Select(g => new EventService
            {
                ServiceId = g.ServiceId,
                Price = 0,
                IsGift = true,
                EventState = new()
            }));

            @event.EventServices = eventServices;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _emailService.SendNotificationEmailAsync(offer.Organizer.User.Email, "Offer Accepted", $"Your offer for the event {@event.Name} is accepted by {user.UserName}.");

            _logger.LogInformation("Client event offer accepted for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "offer_accepted_success",
                Message = "Offer accepted successfully"
            });
        }

        /// <summary>
        /// Deletes an event that has not yet had its contract signed.
        /// </summary>
        /// <param name="eventId">The ID of the event to delete.</param>
        /// <returns>Confirmation of the event deletion.</returns>
        [HttpDelete("event/{eventId}")]
        public async Task<IActionResult> DeleteClientEvent(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Events)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var @event = await _context.Events
                .Include(e => e.EventServices)
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferEventServices)
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferGifts)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });

            if (@event.IsContractSigned || @event.OrganizerId != null)
                return UnprocessableEntity(new
                {
                    Type = "contract_signed",
                    Message = "The contract is already signed."
                });

            @event.IsDeleted = true;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Client event deleted for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "event_deleted",
                Message = "Event deleted successfully"
            });
        }

        /// <summary>
        /// Adds a review for an event by the authenticated client.
        /// </summary>
        public class ReviewDto
        {
            [Required]
            [Range(1, 5)]
            public int Rating { get; set; }
            [Required]
            [MaxLength(500)]
            [MinLength(1)]
            public string Comment { get; set; }
        }

        /// <summary>
        /// Adds a review for a completed event.
        /// The review is associated with both the event and the organizer.
        /// </summary>
        /// <param name="eventId">The ID of the event to review.</param>
        /// <param name="reviewData">The review data including rating and comment.</param>
        /// <returns>Confirmation of the review creation.</returns>
        [HttpPost("event/{eventId}/review")]
        public async Task<IActionResult> AddClientEventReview(int eventId, [FromBody] ReviewDto reviewData)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });

            var user = await _context.Users
                .Include(u => u.Reviews)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var @event = await _context.Events
                .Include(e => e.Organizer)
                .ThenInclude(o => o!.User)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });

            // This comes first because the OrganizerId is required for the review
            if (!@event.IsContractSigned || @event.OrganizerId == null)
                return UnprocessableEntity(new
                {
                    Type = "contract_not_signed",
                    Message = "The contract is not signed yet. Use the delete api."
                });

            if (_context.Reviews.Any(r => r.ClientId == user.Id && (r.EventId == eventId || r.OrganizerId == @event.OrganizerId)))
                return UnprocessableEntity(new
                {
                    Type = "review_already_added",
                    Message = "The review is already added."
                });

            if (reviewData.Rating < 1 || reviewData.Rating > 5)
                return BadRequest(new
                {
                    Type = "rating_range",
                    Message = "Rating must be between 1 and 5."
                });
            reviewData.Comment = reviewData.Comment?.Trim() ?? "";
            if (string.IsNullOrEmpty(reviewData.Comment))
                return BadRequest(new
                {
                    Type = "comment_required",
                    Message = "Comment is required."
                });

            if (reviewData.Comment.Length > 500)
                return BadRequest(new
                {
                    Type = "comment_length",
                    Message = "Comment must be less than 500 characters."
                });

            Review newReview = new()
            {
                Rating = reviewData.Rating,
                Comment = reviewData.Comment,
                EventId = eventId,
                ClientId = user.Id,
                OrganizerId = @event.OrganizerId!.Value
            };
            _context.Reviews.Add(newReview);
            await _context.SaveChangesAsync();

            await _emailService.SendNotificationEmailAsync(@event.Organizer.User.Email, "New Review", $"The client {user.UserName} has added a {reviewData.Rating} star review for the event {@event.Name}. {user.UserName} said: \"{reviewData.Comment}\"");

            _logger.LogInformation("Client event review added for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "review_added",
                Message = "Review added successfully"
            });
        }

        /// <summary>
        /// Requests cancellation of a signed event contract.
        /// The request must be approved by the organizer.
        /// </summary>
        /// <param name="eventId">The ID of the event to request cancellation for.</param>
        /// <returns>Confirmation of the cancellation request.</returns>
        [HttpPut("event/{eventId}/cancel")]
        public async Task<IActionResult> RequestCancelClientEvent(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });
            var user = await _context.Users
                .Include(u => u.Events)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var @event = await _context.Events
                .Include(e => e.Organizer)
                .ThenInclude(o => o!.User)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            if (!@event.IsContractSigned || @event.OrganizerId == null)
                return UnprocessableEntity(new
                {
                    Type = "contract_not_signed",
                    Message = "The contract is not signed yet. Use the delete api."
                });
            if (@event.RequestedCancel)
                return UnprocessableEntity(new
                {
                    Type = "cancel_request_sent",
                    Message = "The cancel request is already sent."
                });
            if (@event.RequestedCancelAt != null && DateTime.Now.Subtract(@event.RequestedCancelAt.Value).TotalHours < 1)
                return UnprocessableEntity(new
                {
                    Type = "cancel_request_not_expired",
                    Message = "The cancel request is already sent and not expired yet."
                });

            @event.RequestedCancel = true;
            @event.RequestedCancelAt = DateTime.Now;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _emailService.SendNotificationEmailAsync(@event.Organizer.User.Email, "Cancel Request", $"The client {user.UserName} has requested to cancel the event {@event.Name}.");

            _logger.LogInformation("Client event cancel request sent for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "cancel_request_sent_success",
                Message = "Cancel request sent successfully"
            });
        }

        /// <summary>
        /// Generates a PDF invoice for a paid event.
        /// The PDF is localized based on the specified language.
        /// </summary>
        /// <param name="eventId">The ID of the event to generate the invoice for.</param>
        /// <param name="lang">The language code for the invoice localization.</param>
        /// <returns>The generated PDF invoice file.</returns>
        [HttpGet("events/{eventId}/generate-pdf/{lang}")]
        public async Task<IActionResult> GenerateEventPdf(int eventId, string lang)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });
            var user = await _context.Users
                .Include(u => u.Organizer)
                .Include(u => u.Billing)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });
            if (user.Billing == null)
                return UnprocessableEntity(new
                {
                    Type = "billing_info_required",
                    Message = "Billing information is required."
                });
            if (string.IsNullOrEmpty(user.Billing.Country?.Trim()) || string.IsNullOrEmpty(user.Billing.City?.Trim()) || string.IsNullOrEmpty(user.Billing.Address?.Trim()) || string.IsNullOrEmpty(user.Billing.Zip?.Trim()) || string.IsNullOrEmpty(user.Billing.Name?.Trim()))
                return UnprocessableEntity(new
                {
                    Type = "billing_info_required",
                    Message = "Billing information is required."
                });

            lang = lang.ToLower().Trim();
            List<string> validLangs = ["hu", "en", "de", "it", "cz", "ru", "jp"];
            if (lang.Length != 2 || !validLangs.Contains(lang))
            {
                return BadRequest(new
                {
                    Type = "invalid_language_code",
                    Message = "Invalid language code"
                });
            }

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
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            if (@event.ClientId != userId)
                return Unauthorized(new
                {
                    Type = "pdf_not_authorized",
                    Message = "You are not authorized to generate a PDF for this event."
                });
            if (!@event.IsPaid)
                return UnprocessableEntity(new
                {
                    Type = "event_not_paid",
                    Message = "The event is not paid yet."
                });
            var pdfPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "PDFs");
            var pdfFileName = "Event-" + eventId + ".pdf";

            var dictionary = await _context.Translations.ToListAsync();
            IEnumerable<LangDictionaryDto> translations = dictionary.Select(x => new LangDictionaryDto
            {
                Id = x.Id,
                Key = x.Key,
                Value = lang switch
                {
                    "hu" => x.Hu,
                    "en" => x.En,
                    "de" => x.De,
                    "it" => x.It,
                    "cz" => x.Cz,
                    "ru" => x.Ru,
                    _ => x.Hu
                }
            });

            // Generate PDF
            var invoiceGenerator = new InvoiceGenerator();
            var pdf = invoiceGenerator.GenerateInvoice(@event, translations);
            if (pdf == null)
                return StatusCode(500, new
                {
                    Type = "pdf_error",
                    Message = "Error while generating PDF."
                });
            if (!Directory.Exists(pdfPath))
                Directory.CreateDirectory(pdfPath);
            System.IO.File.WriteAllBytes(Path.Combine(pdfPath, pdfFileName), pdf);
            return PhysicalFile(Path.Combine(pdfPath, pdfFileName), "application/pdf", pdfFileName);
        }
    }
}