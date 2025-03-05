using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging;
using System.ComponentModel.DataAnnotations;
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
                            user.Events.SelectMany(e => e.EventServices).Sum(t => t.Price),
                    allEvents = user.Events?.Count ?? 0,
                    eventTypes = eventsIsNullOrZero ? null : 
                            user.Events.Select(e => e.EventType).Distinct(),
                    reviewsCount = user.Reviews?.Count ?? 0,
                    messagesCount = chatsIsNullOrZero ? (int?)null : 
                            user.Chats!.SelectMany(c => c.Messages).Count(),
                    chatsCount = user.Chats?.Count ?? 0,
                    favouriteService = eventsIsNullOrZero ? null : 
                            user.Events.SelectMany(e => e.EventServices).Select(s => s.Service).GroupBy(s => s.Name).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key,
                    mostExpensiveEvent = eventsIsNullOrZero ? null : 
                            user.Events.OrderByDescending(e => e.EventServices.Sum(s => s.Price)).FirstOrDefault(),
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

            foreach (var @event in user.Events)
            {
                @event.IsDeleted = true;
                _context.Entry(@event).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();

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

            _context.Entry(user.Billing).State = EntityState.Modified;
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

            if (user.Events == null || user.Events.Count == 0)
                return NotFound("The user has no events.");

            if (user.Events.Any(e => !e.IsContractSigned && e.OrganizerId != null || e.IsContractSigned && e.OrganizerId == null))
                return UnprocessableEntity("Invalid event data. Check database.");

            var events = new
            {
                PendingEvents = user.Events
                .Where(e => !e.IsContractSigned && e.OrganizerId == null && !e.IsDeleted)
                .Select(@event => new
                {
                    @event.Id,
                    @event.Name,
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
                            @event.Organizer.Id,
                            @event.Organizer.User.UserName
                        },
                        AllPrice = @event.EventServices.Sum(s => s.Price),
                        @event.IsPaid
                    },
                    @event.Description,
                    @event.Location,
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

        [HttpGet("event/{eventId}")]
        public async Task<IActionResult> GetClientEvent(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var @event = user.Events.FirstOrDefault(e => e.Id == eventId && !e.IsDeleted);
            if (@event == null)
                return NotFound("The event was not found.");
            _logger.LogInformation("Client event requested for user: {0}", user.UserName);
            return Ok(@event);
        }

        [HttpGet("coupons")]
        public async Task<IActionResult> GetClientCoupons()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var coupons = user.Coupons.Select(c => new
            {
                c.Id,
                c.Name,
                c.Value
            });
            _logger.LogInformation("Client coupons requested for user: {0}", user.UserName);
            return Ok(coupons);
        }

        public class NewEventData
        {
            [Required]
            public int EventTypeId { get; set; }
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

        [HttpPost("event/add")]
        public async Task<IActionResult> AddClientEvent([FromBody] NewEventData newEventData)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            newEventData.Name = newEventData.Name.Trim();
            newEventData.Description = newEventData.Description?.Trim();
            newEventData.PreferedCity = newEventData.PreferedCity.Trim();

            if (string.IsNullOrEmpty(newEventData.Name) || string.IsNullOrEmpty(newEventData.PreferedCity) || newEventData.PreferedCapacity <= 0 || newEventData.EventTypeId < 0 || newEventData.Services.Count == 0 || newEventData.Date == null)
                return BadRequest("Invalid data. Please provide all required fields.");

            Event newEvent = new Event
            {
                EventTypeId = newEventData.EventTypeId,
                Name = newEventData.Name,
                Description = newEventData.Description,
                Date = newEventData.Date,
                PreferredCity = newEventData.PreferedCity,
                PreferredCapacity = newEventData.PreferedCapacity,
                ClientId = user.Id,
                CreatedAt = DateTime.Now,
                EventServices = [],
            };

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
                    return BadRequest("Error adding service.");

                newEvent.EventServices.Add(new EventService
                {
                    Service = newService
                });
            }

            foreach (var couponId in newEventData.CouponIds)
            {
                Coupon? coupon = user.Coupons.FirstOrDefault(s => s.Id == couponId);
                if (coupon == null)
                    return BadRequest("Invalid coupon id.");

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
                    return BadRequest("Error adding coupon.");

                newEvent.EventServices.Add(new EventService
                {
                    Service = couponService,
                    Price = 0,
                    IsCoupon = true
                });
            }

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Client event added for user: {0}", user.UserName);
            Event? addedEvent = await _context.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.Name == newEventData.Name && e.ClientId == user.Id);

            return Ok(new
            {
                Message = "Client event added successfully",
                Event = new
                {
                    addedEvent.Id,
                    addedEvent.Name,
                    addedEvent.Description,
                    addedEvent.EventType,
                    addedEvent.Date,
                    addedEvent.PreferredCity,
                    addedEvent.PreferredCapacity,
                    EventServices = addedEvent.EventServices.Select(x => new
                    {
                        x.Id,
                        x.Service.Name,
                        x.IsCoupon,
                        x.IsGift
                    }),
                    Coupons = addedEvent.EventServices?
                    .Where(s => s != null && s.Service != null && s.IsCoupon)
                    .Select(s => s.Service.Name)
                    .ToList() ?? []
                }

            });
        }

        //TODO: Place this in the organizer controller
        [HttpGet("organizer-avatar/{organizerId}")]
        public async Task<IActionResult> GetOrganzierAvatar(int organizerId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var organizer = _context.Organizers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId)?.Result?.User;
            if (organizer == null || organizer.IsDeleted)
                return NotFound("The organizer was not found.");

            var uploadsFolder = Path.Combine(_webHostEnvironment.ContentRootPath, "Uploads", "Avatars");

            var extension = new string[] { ".jpg", ".jpeg", ".png" }.FirstOrDefault(ext => System.IO.File.Exists(Path.Combine(uploadsFolder, organizer.Id + ext)));

            if (extension == null)
            {
                organizer.HasAvatar = false;
                _context.Entry(organizer).State = EntityState.Modified;
                await _userManager.UpdateAsync(organizer);
                return NotFound("The user has no avatar.");
            }
            var filename = organizer.Id + extension;
            var filepath = Path.Combine(uploadsFolder, filename);
            return PhysicalFile(filepath, $"image/{extension[1..]}", organizer.Id);
        }

        //TODO: Test this out
        [HttpGet("event/{eventId}/offers")]
        public async Task<IActionResult> GetClientEventOffers(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var @event = await _context.Events
                .Include(e => e.Offers)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);

            if (@event == null)
                return NotFound("The event was not found.");
            if (@event.IsContractSigned || @event.OrganizerId != null)
                return UnprocessableEntity("The contract is already signed.");

            _logger.LogInformation("Client event offers requested for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "Success",
                Message = "Offers found",
                Offers = @event.Offers.Select(o => new
                {
                    o.Id,
                    o.EventDate,
                    o.Location,
                    Organizer = new
                    {
                        o.Organizer.Id,
                        o.Organizer.User.UserName,
                        Avatar = Url.Action("GetOrganzierAvatar", "Client", new { organizerId = o.Organizer.Id }, Request.Scheme)
                    },
                    AllCost = o.OfferEventServices.Sum(s => s.Price),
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
                    })
                })
            });
        }

        [HttpPost("event/{eventId}/acceptoffer/{offerId}")]
        public async Task<IActionResult> AcceptClientEventOffer(int eventId, int offerId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var @event = await _context.Events
                .Include(e => e.Offers)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound("The event was not found.");
            if (@event.IsContractSigned || @event.OrganizerId != null)
                return UnprocessableEntity("The contract is already signed.");

            var offer = @event.Offers.FirstOrDefault(o => o.Id == offerId);
            if (offer == null)
                return NotFound("The offer was not found.");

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
                    return UnprocessableEntity("Invalid offer service.");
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
            _logger.LogInformation("Client event offer accepted for user: {0}", user.UserName);
            return Ok("Offer accepted successfully");
        }

        [HttpDelete("event/{eventId}")]
        public async Task<IActionResult> DeleteClientEvent(int eventId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var @event = await _context.Events
                .Include(e => e.EventServices)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound("The event was not found.");

            //TODO: Find a correct way to cancel the event that is already signed
            if (@event.IsContractSigned || @event.OrganizerId != null)
                return UnprocessableEntity("The contract is already signed.");

            @event.IsDeleted = true;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Client event deleted for user: {0}", user.UserName);
            return Ok("Event deleted successfully");
        }

        [HttpPost("event/{eventId}/review")]
        public async Task<IActionResult> AddClientEventReview(int eventId, [FromBody] (int Rating, string Comment) reviewData)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized("The account is logged out.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return NotFound("The user was not found.");

            var @event = await _context.Events
                .Include(e => e.Organizer)
                .FirstOrDefaultAsync(e => e.Id == eventId && e.ClientId == user.Id && !e.IsDeleted);
            if (@event == null)
                return NotFound("The event was not found.");

            // This comes first because the OrganizerId is required for the review
            if (!@event.IsContractSigned || @event.OrganizerId == null)
                return UnprocessableEntity("The contract is not signed yet.");

            if (_context.Reviews.Any(r => r.ClientId == user.Id && (r.EventId == eventId || r.OrganizerId == @event.OrganizerId)))
                return UnprocessableEntity("The review is already added.");

            if (reviewData.Rating < 1 || reviewData.Rating > 5)
                return BadRequest("Rating must be between 1 and 5.");

            if (string.IsNullOrEmpty(reviewData.Comment))
                return BadRequest("Comment is required.");

            if (reviewData.Comment.Length > 500)
                return BadRequest("Comment must be less or equal to 500 characters.");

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

            _logger.LogInformation("Client event review added for user: {0}", user.UserName);
            return Ok("Review added successfully");
        }

    }

}