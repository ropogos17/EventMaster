using EventMaster.ChatData;
using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EventMaster.Controllers
{
    [Route("api/chat")]
    [ApiController]
    [Authorize]
    public class ChatController : Controller
    {
        const int LOAD_MESSAGE_COUNT = 30;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly EventMasterDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AuthController> _logger;
        private readonly ChatService _chatService;
        private readonly IHubContext<ChatHub> _chathub;

        public ChatController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger,
            ChatService chatService,
            IHubContext<ChatHub> chathub)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _logger = logger;
            _chatService = chatService;
            _chathub = chathub;
        }

        [HttpGet]
        public async Task<IActionResult> GetChats()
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

            var chats = await _chatService.GetUserChats(userId);
            chats = chats.OrderByDescending(c => c.Messages.MaxBy(x => x.CreatedAt)).ToList();
            return Ok(new
            {
                Type = "Success",
                Message = "Chats fetched successfully.",
                Chats = chats.Select(c => new
                {
                    c.Id,
                    Partner = c.ClientId == userId ? c.Organizer.User : c.Client,
                    c.IsSupport,
                    LastMessage = c.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault(),
                    HasSeenLastMessage = c.Messages.OrderByDescending(m => m.CreatedAt)?.FirstOrDefault()?.SenderId == userId || c.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault()?.SeenAt != null
                })
            });
        }

        [HttpGet("{chatId}/messages")]
        public async Task<ActionResult<IEnumerable<Message>>> GetChatMessages(int chatId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var userRole = _userManager.GetRolesAsync(user).Result[0];
            if (!(userRole == "SuperAdmin" || userRole == "Admin" || userRole == "Organizer" || userRole == "Client"))
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is not authorized to create chats."
                });
            }

            try
            {
                var messages = await _chatService.GetChatMessages(chatId, userId);

                await _chatService.MarkMessagesAsRead(chatId, userId);
                return Ok(new
                {
                    Type = "Success",
                    Message = "Messages fetched successfully.",
                    Messages = messages
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "Chat not found."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "User does not have access to this chat."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Type = "Error",
                    ex.Message
                });
            }
        }

        public class CreateChatDto
        {
            public string? PartnerId { get; set; }
            public string Message { get; set; }
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateChat([FromBody] CreateChatDto createChatDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is logged out."
                });
            var user = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The user was not found."
                });
            var userRole = _userManager.GetRolesAsync(user).Result[0];
            if (!(userRole == "SuperAdmin" || userRole == "Admin" || userRole == "Organizer" || userRole == "Client"))
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is not authorized to create chats."
                });
            }

            if (createChatDto.Message == null)
            {
                return BadRequest(new
                {
                    Type = "BadRequest",
                    Message = "Message is required."
                });
            }

            if (createChatDto.PartnerId != null)
            {
                var partner = await _context.Users
                    .Include(u => u.Organizer)
                    .FirstOrDefaultAsync(u => u.Id == createChatDto.PartnerId);
                if (partner == null || partner.IsDeleted)
                    return NotFound(new
                    {
                        Type = "NotFound",
                        Message = "The partner was not found."
                    });
                var organizerId = userRole == "Organizer" && user.Organizer != null ? user.Organizer.Id : partner.Organizer?.Id;
                var clientId = userRole == "Client" && user.Organizer == null ? user.Id : partner.Id;
                if (organizerId == null || clientId == null || user.Id == partner.Id)
                {
                    return BadRequest(new
                    {
                        Type = "BadRequest",
                        Message = "Invalid partner."
                    });
                }
                try
                {
                    var newChat = await _chatService.CreateClientOrganizerChatWithMessage(clientId, organizerId.Value, createChatDto.Message, userId);
                    return Ok(new
                    {
                        Type = "Success",
                        Message = "Chat created successfully.",
                        Chat = newChat
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(new
                    {
                        Type = "Error",
                        ex.Message
                    });
                }
            }
            else
            {
                try
                {
                    var newChat = await _chatService.CreateSupportChatWithMessage(userId, createChatDto.Message);
                    return Ok(new
                    {
                        Type = "Success",
                        Message = "Chat created successfully.",
                        Chat = newChat
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(new
                    {
                        Type = "Error",
                        ex.Message
                    });
                }
            }
        }

        public class SendMessageDto
        {
            public string MessageText { get; set; }
        }

        [HttpPost("{chatId}/send-message")]
        public async Task<IActionResult> SendMessage(int chatId, [FromBody] SendMessageDto sendMessageDto)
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
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("SuperAdmin") && !roles.Contains("Admin")
                && !roles.Contains("Organizer") && !roles.Contains("Client"))
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is not authorized to send messages."
                });
            }

            try
            {
                var message = await _chatService.AddMessage(chatId, userId, sendMessageDto.MessageText);
                await _chathub.Clients.Group(chatId.ToString()).SendAsync("SendMessage", chatId, sendMessageDto.MessageText);

                return Ok(new
                {
                    Type = "Success",
                    Message = "Message sent successfully.",
                    ChatMessage = message
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Type = "Error",
                    ex.Message
                });
            }
        }
    }
}
