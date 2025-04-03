using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Email.Services;
using EventMaster.Models;
using iText.Kernel.Pdf.Canvas.Parser;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text;

namespace EventMaster.Controllers
{
    /// <summary>
    /// Controller responsible for organizer-specific operations in the EventMaster application.
    /// Handles event management, offer creation, invoice management, location management,
    /// and organizer profile administration. Access is restricted to users with 
    /// Organizer or SuperAdmin roles.
    /// </summary>
    [Route("api/organizer")]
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
        private readonly IEmailService _emailService;

        public OrganizerController(
            UserManager<User> userManager,
            ILogger<UserController> logger,
            IWebHostEnvironment webHostEnvironment,
            EventMasterDbContext context,
            ITokenService tokenService,
            RoleManager<IdentityRole> roleManager,
            IEmailService emailService)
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
        /// Retrieves the profile information for the authenticated organizer.
        /// Includes personal data, event statistics, billing information, and other organizer-specific details.
        /// </summary>
        /// <returns>Detailed organizer profile information.</returns>
        [HttpGet("profile")]
        public async Task<IActionResult> GetOrganizerProfile()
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
                .ThenInclude(o => o!.Events)
                .ThenInclude(e => e.EventType)
                .Include(u => u.Events)
                .ThenInclude(e => e.Location)
                .Include(u => u.Billing)
                .Include(u => u.TwoFA)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            // Double check if the user is an organizer
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(o => o.Events)
                .ThenInclude(e => e.EventType)
                .Include(o => o.EventTypes)
                .Include(o => o.Chats)
                .ThenInclude(c => c.Messages)
                .Include(o => o.Reviews)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });

            bool eventsIsNullOrZero = organizer.Events == null || organizer.Events.Count == 0;
            bool chatsIsNullOrZero = organizer.Chats == null || organizer.Chats.Count == 0;

            var organizerProfileData = new
            {
                userName = user.UserName,
                email = user.Email,
                phoneNumber = user.PhoneNumber,
                organizer.Description,
                organizer.Location,
                organizer.EventTypes
            };

            var organizerProfileSecurity = new
            {
                lastPasswordChange = user.LastPasswordChange,
                twoFactorEnabled = user.TwoFactorEnabled,
                twoFA = user.TwoFA
            };

            var registrated = user.CreatedAt;
            var allSpends = eventsIsNullOrZero ? null :
                    organizer.Events!.Where(e => e.IsPaid).SelectMany(e => e.EventServices).Sum(t => t.Price) - organizer.Events?.Where(e => e.IsPaid).SelectMany(e => e.EventServices).Sum(t => t.Price);
            var allEvents = organizer.Events?.Count ?? 0;
            var eventTypes = eventsIsNullOrZero ? null :
                    organizer.Events!.Select(e => e.EventType).Distinct();
            var reviewsCount = organizer.Reviews?.Count ?? 0;
            var messagesCount = chatsIsNullOrZero ? (int?)null :
                    organizer.Chats!.SelectMany(c => c.Messages).Count();
            var chatsCount = organizer.Chats?.Count ?? 0;
            var favouriteService = eventsIsNullOrZero ? null :
                    organizer.Events!.SelectMany(e => e.EventServices).Select(s => s.Service).GroupBy(s => s.Name).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key;
            var mostExpensiveEvent = eventsIsNullOrZero ? null :
                    organizer.Events!.Where(e => e.IsPaid).OrderByDescending(e => e.EventServices.Sum(s => s.Price)).FirstOrDefault();



            var organizerProfileOtherInfos = new
            {
                registrated,
                allSpends,
                allEvents,
                eventTypes,
                reviewsCount,
                messagesCount,
                chatsCount,
                favouriteService,
                mostExpensiveEvent
            };


            var organizerProfile = new
            {
                id = user.Id,
                roles = await _userManager.GetRolesAsync(user),
                isAuthenticated = user.IsAuthenticated,
                data = organizerProfileData,
                security = organizerProfileSecurity,
                billing = user.Billing,
                otherInfos = organizerProfileOtherInfos
            };

            _logger.LogInformation("Organizer profile requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "organizer_profile_data",
                Message = "Organizer profile data",
                Organizer = organizerProfile
            });
        }

        /// <summary>
        /// Updates the profile information of the authenticated organizer.
        /// </summary>
        public class OrganizerDataDto
        {
            public string? UserName { get; set; }
            public string? Email { get; set; }
            public string? PhoneNumber { get; set; }
            public string? Description { get; set; }
            public string? Location { get; set; }
            public string[]? EventTypes { get; set; }
        }

        /// <summary>
        /// Updates the profile information for the authenticated organizer.
        /// Handles changes to username, email, phone number, description, location, and event types.
        /// </summary>
        /// <param name="updateOrganizerDto">The updated organizer profile data.</param>
        /// <returns>Confirmation of the profile update.</returns>
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateOrganizerProfile([FromBody] OrganizerDataDto updateOrganizerDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "account_logged_out",
                    Message = "The account is logged out."
                });
            var user = await _context.Users
                .Include(u => u.Organizer!)
                .ThenInclude(o => o.EventTypes)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });

            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.EventTypes)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });

            if (updateOrganizerDto.EventTypes != null)
            {
                if (organizer.EventTypes == null)
                    organizer.EventTypes = [];
                else
                    organizer.EventTypes.Clear();

                _context.Entry(organizer).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                foreach (var eventType in updateOrganizerDto.EventTypes.Where(e => e != null).Select(e => e.Trim()))
                {
                    if (string.IsNullOrWhiteSpace(eventType))
                        return BadRequest(new
                        {
                            Type = "invalid_event_type_fields",
                            Message = "Invalid event type data. Please provide all required fields."
                        });
                    if (eventType.Length < 3 || eventType.Length > 50)
                        return BadRequest(new
                        {
                            Type = "invalid_event_type_length",
                            Message = "Invalid event type data. The event type must be between 3 and 50 characters."
                        });
                    if (eventType.All(c => !char.IsLetter(c)))
                        return BadRequest(new
                        {
                            Type = "invalid_event_type_content",
                            Message = "Invalid event type data. The event type must contain at least one letter."
                        });

                    var eventTypeEntity = await _context.EventTypes.FirstOrDefaultAsync(x => x.Name == eventType.Trim());
                    if (eventTypeEntity == null)
                    {
                        var newEventType = new Models.EventType { Name = eventType.Trim() };
                        await _context.EventTypes.AddAsync(newEventType);
                        eventTypeEntity = newEventType;
                    }
                    organizer.EventTypes.Add(eventTypeEntity);
                }
            }

            user.UserName = updateOrganizerDto.UserName?.Trim() ?? user.UserName;
            user.Email = updateOrganizerDto.Email?.Trim() ?? user.Email;
            user.PhoneNumber = updateOrganizerDto.PhoneNumber?.Trim() ?? user.PhoneNumber;
            organizer.Description = updateOrganizerDto.Description?.Trim() ?? organizer.Description;
            organizer.Location = updateOrganizerDto.Location?.Trim() ?? organizer.Location;
            _context.Entry(organizer).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _userManager.UpdateAsync(user);
            _logger.LogInformation("Client profile updated for user: {0}", user.UserName);
            return Ok(new
            {
                Type = "organizer_profile_updated",
                Message = "Organizer profile updated successfully",
                User = new
                {
                    user.UserName,
                    user.Email,
                    user.PhoneNumber,
                    organizer.Description,
                    organizer.Location,
                    organizer.EventTypes
                }
            });
        }

        /// <summary>
        /// Retrieves all events associated with the authenticated organizer.
        /// Groups events into pending (awaiting organizer acceptance) and signed (contract signed).
        /// </summary>
        /// <returns>List of organizer events with their details.</returns>
        [HttpGet("events")]
        public async Task<IActionResult> GetOrganizerEvents()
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.Events)
                .ThenInclude(e => e.EventType)
                .Include(o => o.Events)
                .ThenInclude(e => e.Client)
                .Include(o => o.Events)
                .ThenInclude(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(o => o.Events)
                .ThenInclude(e => e.Location)
                .Include(o => o.EventTypes)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });

            if (organizer.Events.Any(e => !e.IsContractSigned && e.OrganizerId != null || e.IsContractSigned && e.OrganizerId == null))
                return UnprocessableEntity(new
                {
                    Type = "invalid_contract_status",
                    Message = "The organizer has events with invalid contract status. Check database."
                });

            var allOrganizerEvents = await _context.Events
                .Include(e => e.EventType)
                .Include(e => e.Client)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .Include(e => e.Location)
                .Where(e => !e.IsDeleted && (
                (e.OrganizerId == organizerId && e.IsContractSigned)
                    || (organizer.EventTypes != null
                        && organizer.EventTypes.Select(x => x.Id).Contains(e.EventType.Id)
                        && e.OrganizerId == null
                        && !e.IsContractSigned)))
                .ToListAsync();

            var PendingEvents = allOrganizerEvents.Where(e => !e.IsContractSigned && e.OrganizerId == null).Select(e =>
            {
                var pendingEvent = new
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
                };

                return pendingEvent;
            });

            var events = new
            {
                PendingEvents,
                SignedEvents = allOrganizerEvents.Where(e => e.IsContractSigned && e.OrganizerId == organizerId).Select(e =>
                {
                    var pdfPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "PDFs");
                    var pdfFileName = "Invoice-" + e.Id + ".pdf";
                    bool hadUploadedInvoice = System.IO.File.Exists(Path.Combine(pdfPath, pdfFileName));
                    var hadUploadedInvoiceUrlAction = hadUploadedInvoice ? Url.Action("DownloadInvoicePdf", "Organizer", new { eventId = e.Id }) : Url.Action("UploadInvoicePdf", "Organizer", new { eventId = e.Id });

                    return new
                    {
                        e.Id,
                        e.Name,
                        EventType = e.EventType?.Name,
                        e.Date,
                        Client = new
                        {
                            e.Client.Id,
                            e.Client.UserName
                        },
                        AllPrice = e.EventServices.Sum(s => s.Price) - e.EventServices.Where(s => s.IsCoupon).Sum(s => s.Price),
                        e.Description,
                        e.CreatedAt,
                        HadUploadedInvoiceUrlAction = hadUploadedInvoiceUrlAction,
                        e.IsPaid,
                        e.PayDate,
                        e.RequestedCancel,
                        e.RequestedCancelAt,
                        EventServices = e.EventServices?.Select(s => new
                        {
                            s.Id,
                            s.Service.Name,
                            s.EventState,
                            s.Price,
                            s.IsCoupon,
                            s.IsGift
                        }),
                        e.Location,
                        OtherInformation = new
                        {
                            e.CreatedAt,
                            e.PayDate,
                            ClientPhoneNumber = e.Client.PhoneNumber
                        }
                    };
                })
            };
            _logger.LogInformation("Organizer events requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "organizer_events_data",
                Message = "Organizer events data",
                Events = events
            });
        }

        /// <summary>
        /// Retrieves details for a specific event associated with the authenticated organizer.
        /// </summary>
        /// <param name="eventId">The ID of the event to retrieve.</param>
        /// <returns>Detailed information about the requested event.</returns>
        [HttpGet("events/{eventId}")]
        public async Task<IActionResult> GetOrganizerEvent(int eventId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .Include(e => e.Location)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || !(@event.OrganizerId == organizerId || organizer.EventTypes != null && organizer.EventTypes.Select(x => x.Id).Contains(@event.EventType.Id)) || @event.IsDeleted)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            _logger.LogInformation("Organizer event requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "organizer_event_data_fetched",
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

        /// <summary>
        /// Marks an event as paid and records the payment date.
        /// Sends notification email to the client about the payment.
        /// </summary>
        /// <param name="eventId">The ID of the event to mark as paid.</param>
        /// <returns>Confirmation of the payment update.</returns>
        [HttpPut("events/{eventId}/pay")]
        public async Task<IActionResult> PayForEvent(int eventId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .Include(e => e.Location)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted || !@event.IsContractSigned || @event.Client == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            if (@event.IsPaid || @event.PayDate != null)
                return BadRequest(new
                {
                    Type = "event_already_paid",
                    Message = "The event is already paid."
                });
            @event.IsPaid = true;
            @event.PayDate = DateTime.Now;
            _context.Entry(@event).State = EntityState.Modified;

            await _emailService.SendNotificationEmailAsync(@event.Client.Email, "Event paid", $"The event {@event.Name} has been paid by the organizer {user.UserName}. You can download the invoice from the EventMaster website.");

            await _context.SaveChangesAsync();
            _logger.LogInformation("Event paid for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "event_paid_success_exclamation",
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

        /// <summary>
        /// Updates the status of a specific service within an event.
        /// Toggles between Pending and Completed states.
        /// </summary>
        /// <param name="eventId">The ID of the event.</param>
        /// <param name="eventServiceId">The ID of the service to update.</param>
        /// <returns>Confirmation of the status update.</returns>
        [HttpPut("events/{eventId}/change-event-status/{eventServiceId}")]
        public async Task<IActionResult> ChangeEventServiceState(int eventId, int eventServiceId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.Location)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted || !@event.IsContractSigned)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            var eventService = @event.EventServices?.FirstOrDefault(s => s.Id == eventServiceId);
            if (eventService == null || eventService.EventState == null)
                return NotFound(new
                {
                    Type = "eventstate_not_found",
                    Message = "The eventstate was not found."
                });
            eventService.EventState = await _context.EventStates.FirstOrDefaultAsync(s => s.Name == (eventService.EventState.Name == EventStateType.Pending ? EventStateType.Completed : EventStateType.Pending));
            _context.Entry(eventService).State = EntityState.Modified;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Event state changed for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "event_state_changed",
                Message = "Event state changed successfully",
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

        /// <summary>
        /// Accepts a client's request to cancel an event.
        /// Marks the event as deleted and sends notification to the client.
        /// </summary>
        /// <param name="eventId">The ID of the event to cancel.</param>
        /// <returns>Confirmation of the cancellation.</returns>
        [HttpPut("events/{eventId}/cancel-accept")]
        public async Task<IActionResult> AcceptCancelEvent(int eventId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });

            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.Location)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted
                || !@event.IsContractSigned || @event.RequestedCancelAt == null || !@event.RequestedCancel || @event.Client == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });

            @event.IsDeleted = true;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _emailService.SendNotificationEmailAsync(@event.Client.Email, "Event canceled", $"Your cancel request for the event {@event.Name} has been accepted by the organizer {user.UserName}. You can check the details from the EventMaster website.");

            _logger.LogInformation("Event canceled for organizer: {0}", organizer.User.UserName);
            return Ok(new
            {
                Type = "event_canceled_success",
                Message = "Event canceled successfully",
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

        /// <summary>
        /// Declines a client's request to cancel an event.
        /// Clears the cancellation request flag and notifies the client.
        /// </summary>
        /// <param name="eventId">The ID of the event.</param>
        /// <returns>Confirmation of the cancellation decline.</returns>
        [HttpPut("events/{eventId}/cancel-decline")]
        public async Task<IActionResult> DeclineCancelEvent(int eventId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.Location)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted
                || !@event.IsContractSigned || @event.RequestedCancelAt == null || !@event.RequestedCancel || @event.Client == null)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            @event.RequestedCancel = false;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            await _emailService.SendNotificationEmailAsync(@event.Client.Email, "Event cancel declined", $"Your cancel request for the event {@event.Name} has been declined by the organizer <b>{user.UserName}</b>. You will be able to request again later. You can check the details from the EventMaster website.");

            _logger.LogInformation("Event cancel declined for organizer: {0}", organizer.User.UserName);
            return Ok(new
            {
                Type = "event_cancel_declined_success",
                Message = "Event cancel declined successfully",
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

        /// <summary>
        /// Updates the date and location of an event.
        /// </summary>
        public class FormDataDto
        {
            public int? newLocationId { get; set; }
            public DateTime? newDate { get; set; }
        }

        /// <summary>
        /// Updates the date and location of an event.
        /// </summary>
        /// <param name="eventId">The ID of the event to update.</param>
        /// <param name="formData">The updated date and location information.</param>
        /// <returns>Confirmation of the update with the modified event details.</returns>
        [HttpPut("events/{eventId}/date-and-location")]
        public async Task<IActionResult> UpdateDateAndLocation(int eventId, [FromBody] FormDataDto formData)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.EventState)
                .Include(e => e.Location)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted
                || !@event.IsContractSigned)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });

            if (formData.newLocationId != null)
            {
                var location = await _context.Locations.FindAsync(formData.newLocationId);
                if (location == null)
                    return NotFound(new
                    {
                        Type = "location_not_found",
                        Message = "The location was not found."
                    });
                @event.Location = location;
            }
            @event.Date = formData.newDate ?? @event.Date;
            _context.Entry(@event).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            _logger.LogInformation("Event date and location updated for organizer: {0}", organizer.User.UserName);
            return Ok(new
            {
                Type = "event_date_location_updated",
                Message = "Event date and location updated successfully",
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

        /// <summary>
        /// Adds a new location for the authenticated organizer.
        /// </summary>
        public class LocationDataDto
        {
            public string? Name { get; set; }
            public string? Address { get; set; }
            public uint? Capacity { get; set; }
        }

        /// <summary>
        /// Adds a new venue location to the system.
        /// </summary>
        /// <param name="locationData">Location data including name, address, and capacity.</param>
        /// <returns>The newly created location.</returns>
        [HttpPost("add-location")]
        public async Task<IActionResult> AddLocation([FromBody] LocationDataDto locationData)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers.FindAsync(organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            if (locationData.Name == null || locationData.Address == null || locationData.Capacity == null)
                return BadRequest(new
                {
                    Type = "invalid_location_data",
                    Message = "Invalid location data. Please provide all required fields."
                });
            var location = new Location
            {
                Name = locationData.Name.Trim(),
                Address = locationData.Address.Trim(),
                Capacity = Convert.ToInt32(locationData.Capacity.Value)
            };
            await _context.Locations.AddAsync(location);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Location added for organizer: {0}", organizer.User.UserName);
            return Ok(new
            {
                Type = "location_added",
                Message = "Location added successfully",
                Location = location
            });
        }

        /// <summary>
        /// Adds an offer to a specific event.
        /// </summary>
        public class OfferDataDto
        {
            public DateTime? Date { get; set; }
            [Required]
            public int LocationId { get; set; }
            [Required]
            public List<OfferEventServiceDataDto> OfferEventServices { get; set; }
            public List<string> OfferGifts { get; set; } = [];
        }

        /// <summary>
        /// Represents the data for an offer event service.
        /// </summary>
        public class OfferEventServiceDataDto
        {
            public int EventServiceId { get; set; }
            public int Price { get; set; }
        }

        /// <summary>
        /// Creates an offer for a pending event.
        /// Includes pricing, event date, location, and optional gifts.
        /// </summary>
        /// <param name="eventId">The ID of the event to create an offer for.</param>
        /// <param name="offerData">Offer details including services, prices, and gifts.</param>
        /// <returns>The newly created offer.</returns>
        [HttpPost("events/{eventId}/add-offer")]
        public async Task<IActionResult> AddOffer(int eventId, [FromBody] OfferDataDto offerData)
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

            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.EventTypes)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.EventType)
                .Include(e => e.Offers)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.Client)
                .FirstOrDefaultAsync(e => e.Id == eventId);
            if (@event == null || @event.OrganizerId != null || @event.IsDeleted || @event.ClientId == null
                || @event.IsContractSigned || !(organizer.EventTypes != null && organizer.EventTypes.Select(x => x.Id).Contains(@event.EventType.Id)))
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            if (offerData.OfferEventServices == null || offerData.OfferEventServices.Count == 0)
                return BadRequest(new
                {
                    Type = "invalid_offer_data_service",
                    Message = "Invalid offer data. Please provide at least one service data."
                });
            if (@event.EventServices.Count != offerData.OfferEventServices.Select(s => s.EventServiceId).Distinct().Count())
                return BadRequest(new
                {
                    Type = "invalid_offer_data_unique",
                    Message = "Invalid offer data. The service data must be unique."
                });
            if (offerData.OfferEventServices.Any(s => s.Price < 0))
                return BadRequest(new
                {
                    Type = "invalid_offer_data_price",
                    Message = "Invalid offer data. The price must be greater than or equal to zero."
                });
            offerData.OfferGifts = offerData.OfferGifts.Where(g => !string.IsNullOrWhiteSpace(g)).Select(g => char.ToUpper(g[0]) + g[1..].ToLower()).ToList();
            if (offerData.OfferGifts.Count != offerData.OfferGifts.Distinct().Count())
                return BadRequest(new
                {
                    Type = "duplicate_gift_data",
                    Message = "Duplicate gift data found. Please provide unique gift data."
                });
            if (offerData.Date < DateTime.Now)
                return BadRequest(new
                {
                    Type = "invalid_offer_data_date",
                    Message = "Invalid offer data. The date must be greater than or equal to the current date."
                });

            try
            {
                var services = await _context.Services.ToListAsync();
                if (services == null || services.Count == 0)
                    throw new InvalidDataException("No services found in the database.");

                foreach (var offerGiftName in offerData.OfferGifts)
                {
                    var service = await _context.Services.FirstOrDefaultAsync(s => s.Name == offerGiftName);
                    if (service == null)
                    {
                        Service newService = new()
                        {
                            Name = offerGiftName
                        };
                        await _context.Services.AddAsync(newService);
                    }
                }
                await _context.SaveChangesAsync();

                Location? location = await _context.Locations.FindAsync(offerData.LocationId);
                if (location == null)
                    return NotFound(new
                    {
                        Type = "location_not_found",
                        Message = "The location was not found."
                    });

                services = await _context.Services.ToListAsync();

                List<OfferGift> offerGifts = [];
                foreach (var offerGiftName in offerData.OfferGifts)
                {
                    var service = services.FirstOrDefault(s => s.Name == offerGiftName);
                    if (service == null)
                    {
                        service = new Service
                        {
                            Name = offerGiftName
                        };
                        await _context.Services.AddAsync(service);
                    }
                    OfferGift offerGift = new()
                    {
                        Service = service
                    };
                    offerGifts.Add(offerGift);
                }

                var offer = new Offer
                {
                    EventDate = offerData.Date ?? @event.Date ?? throw new InvalidOperationException("Event date cannot be null"),
                    Location = location,
                    Organizer = organizer,
                    Event = @event,
                    OfferEventServices = offerData.OfferEventServices.Select(s => new OfferEventService
                    {
                        EventService = @event.EventServices.FirstOrDefault(es => es.Id == s.EventServiceId) ?? throw new InvalidDataException("Event service not found"),
                        Price = s.Price
                    }).ToList(),
                    OfferGifts = offerGifts

                };
                @event.Offers.Add(offer);
                _context.Entry(@event).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                // Send notification email to the client
                await _emailService.SendNotificationEmailAsync(@event.Client.Email, "Offer added", $"The offer for the event {@event.Name} has been added by {organizer.User.UserName}. Please check your account for more details.");

                _logger.LogInformation("Offer added for organizer: {0}", organizer.User.UserName);
                return Ok(new
                {
                    Type = "offer_added_success",
                    Message = "Offer added successfully",
                    Offer = offer
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Type = "unexpected_error",
                    ex.Message
                });
            }
        }

        /// <summary>
        /// Retrieves all offers made by the authenticated organizer for a specific event.
        /// </summary>
        /// <param name="eventId">The ID of the event to retrieve offers for.</param>
        /// <returns>List of offers with their details.</returns>
        [HttpGet("event/{eventId}/offers")]
        public async Task<IActionResult> GetOrganizerEventOffers(int eventId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.EventTypes)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferEventServices)
                .ThenInclude(s => s.EventService)
                .ThenInclude(s => s.Service)
                .Include(e => e.Offers)
                .ThenInclude(o => o.Organizer)
                .ThenInclude(o => o.User)
                .Include(e => e.Offers)
                .ThenInclude(o => o.OfferGifts)
                .ThenInclude(g => g.Service)
                .Include(e => e.Offers)
                .ThenInclude(o => o.Location)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .FirstOrDefaultAsync(e => e.Id == eventId && !e.IsDeleted);
            if (@event == null || @event.OrganizerId != null || @event.IsDeleted
                || @event.IsContractSigned || !(organizer.EventTypes != null && organizer.EventTypes.Select(x => x.Id).Contains(@event.EventType.Id)))
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            _logger.LogInformation("Event offers requested for organizer: {0}", user.UserName);
            return Ok(new
            {
                Type = "offers_found",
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
                        },
                    }),
                    Gifts = o.OfferGifts.Select(g => new
                    {
                        g.Id,
                        g.Service.Name
                    })
                })
            });
        }

        /// <summary>
        /// Deletes an offer made by the authenticated organizer.
        /// </summary>
        /// <param name="offerId">The ID of the offer to delete.</param>
        /// <returns>Confirmation of the offer deletion.</returns>
        [HttpDelete("offers/{offerId}")]
        public async Task<IActionResult> DeleteOffer(int offerId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });

            var organizer = await _context.Organizers
                .Include(o => o.EventTypes)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var offer = await _context.Offers
                .Include(o => o.Organizer)
                .Include(o => o.OfferEventServices)
                .ThenInclude(s => s.EventService)
                .Include(o => o.OfferGifts)
                .Include(o => o.Event)
                .FirstOrDefaultAsync(o => o.Id == offerId);
            if (offer == null || offer.OrganizerId != organizerId || offer.Event.OrganizerId != null || offer.Event.IsDeleted || offer.Event.IsContractSigned)
                return NotFound(new
                {
                    Type = "offer_not_found",
                    Message = "The offer was not found."
                });

            // Remove offer event services
            foreach (var offerEventService in offer.OfferEventServices)
            {
                _context.Entry(offerEventService).State = EntityState.Deleted;
            }

            _context.Offers.Remove(offer);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Offer deleted for organizer: {0}", organizer.User.UserName);
            return Ok(new
            {
                Type = "offer_deleted",
                Message = "Offer deleted successfully"
            });
        }

        /// <summary>
        /// Uploads an invoice PDF for a specific event.
        /// Validates the file type, size, and format before saving.
        /// </summary>
        /// <param name="eventId">The ID of the event.</param>
        /// <param name="file">The invoice PDF file to upload.</param>
        /// <returns>Confirmation of the upload.</returns>
        [HttpPost("events/{eventId}/upload-invoice-pdf")]
        public async Task<IActionResult> UploadInvoicePdf(int eventId, IFormFile file)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });

            if (file == null || file.Length == 0)
                return BadRequest(new
                {
                    Type = "invalid_file_data",
                    Message = "Invalid file data. Please provide a file."
                });
            if (file.Length > 5242880)
                return BadRequest(new
                {
                    Type = "invalid_file_size",
                    Message = "Invalid file data. The file size must be less than 10MB."
                });
            if (file.ContentType != "application/pdf")
                return BadRequest(new
                {
                    Type = "invalid_file_type",
                    Message = "Invalid file data. The file must be a PDF."
                });
            if (file.FileName == null || !file.FileName.EndsWith(".pdf"))
                return BadRequest(new
                {
                    Type = "invalid_file_extension",
                    Message = "Invalid file data. The file must have a PDF extension."
                });
            // Check if file exists
            var pdfPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "PDFs");
            var pdfFileName = "Invoice-" + eventId + ".pdf";
            var fullPath = Path.Combine(pdfPath, pdfFileName);
            if (System.IO.File.Exists(fullPath))
                return BadRequest(new
                {
                    Type = "invalid_file_exists",
                    Message = "Invalid file data. The file already exists."
                });

            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.Location)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted || !@event.IsContractSigned)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });

            if (!Directory.Exists(pdfPath))
                Directory.CreateDirectory(pdfPath);
            try
            {
                using (var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                {
                    await file.CopyToAsync(stream);
                }
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    Type = "invalid_file_upload",
                    Message = "Invalid file data. The file could not be uploaded."
                });
            }


            return Ok(new
            {
                Type = "invoice_pdf_uploaded",
                Message = "Invoice PDF uploaded successfully"
            });
        }

        /// <summary>
        /// Downloads an invoice PDF for a specific event.
        /// </summary>
        /// <param name="eventId">The ID of the event.</param>
        /// <returns>The invoice PDF file.</returns>
        [HttpGet("events/{eventId}/download-invoice-pdf")]
        public async Task<IActionResult> DownloadInvoicePdf(int eventId)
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
            var organizerId = user.OrganizerId;
            if (organizerId == null)
                return NotFound(new
                {
                    Type = "not_organizer",
                    Message = "The user is not an organizer."
                });
            var organizer = await _context.Organizers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId);
            if (organizer == null)
                return NotFound(new
                {
                    Type = "organizer_not_found",
                    Message = "The organizer was not found."
                });
            var @event = await _context.Events
                .Include(e => e.Client)
                .Include(e => e.EventType)
                .Include(e => e.EventServices)
                .ThenInclude(s => s.Service)
                .Include(e => e.Location)
                .FirstOrDefaultAsync(x => x.Id == eventId);
            if (@event == null || @event.OrganizerId != organizerId || @event.IsDeleted || !@event.IsContractSigned)
                return NotFound(new
                {
                    Type = "event_not_found",
                    Message = "The event was not found."
                });
            var pdfPath = Path.Combine(_webHostEnvironment.ContentRootPath, "Files", "PDFs");
            var pdfFileName = "Invoice-" + eventId + ".pdf";
            var fullPath = Path.Combine(pdfPath, pdfFileName);
            if (!System.IO.File.Exists(fullPath))
                return NotFound(new
                {
                    Type = "invoice_pdf_not_found",
                    Message = "The invoice PDF was not found. Upload the invoice PDF first."
                });
            var memory = new MemoryStream();
            using (var stream = new FileStream(fullPath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            return File(memory, "application/pdf", pdfFileName);
        }
    }
}