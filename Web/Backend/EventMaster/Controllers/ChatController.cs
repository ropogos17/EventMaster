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
    /// <summary>
    /// Controller responsible for chat functionality between users.
    /// Manages chat conversations, messages, and real-time notifications.
    /// Access is restricted to authenticated users.
    /// </summary>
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

        /// <summary>
        /// Retrieves all chats associated with the authenticated user.
        /// Includes chat partner information and latest message for each chat.
        /// </summary>
        /// <returns>List of chats with their associated data.</returns>
        [HttpGet]
        public async Task<IActionResult> GetChats()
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

            var chats = await _chatService.GetUserChats(userId);
            chats = chats.OrderByDescending(c =>
            {
                var lastMessage = c.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();
                return lastMessage?.CreatedAt ?? c.CreatedAt;
            }).ToList();
            return Ok(new
            {
                Type = "chats_fetched",
                Message = "Chats fetched successfully.",
                Chats = chats.Select(c =>
                {
                    var lastMessage = c.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();
                    var partner = c.IsSupport ? null : c.ClientId == userId ? c.Organizer.User : c.Client;
                    return new
                    {
                        c.Id,
                        Partner = partner,
                        c.IsSupport,
                        LastMessage = lastMessage,
                        HasSeenLastMessage = lastMessage?.SenderId == userId || lastMessage?.SeenAt != null
                    };
                })
            });
        }

        /// <summary>
        /// Retrieves messages for a specific chat conversation.
        /// Also marks messages as read for the authenticated user.
        /// </summary>
        /// <param name="chatId">The ID of the chat to retrieve messages from.</param>
        /// <returns>List of messages in the specified chat.</returns>
        [HttpGet("{chatId}/messages")]
        public async Task<ActionResult<IEnumerable<Message>>> GetChatMessages(int chatId)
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
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });
            var userRole = _userManager.GetRolesAsync(user).Result[0];
            if (!(userRole == "SuperAdmin" || userRole == "Admin" || userRole == "Organizer" || userRole == "Client"))
            {
                return Unauthorized(new
                {
                    Type = "not_authorized_chat",
                    Message = "The account is not authorized to create chats."
                });
            }

            try
            {
                var messages = await _chatService.GetChatMessages(chatId, userId);

                await _chatService.MarkMessagesAsRead(chatId, userId);
                return Ok(new
                {
                    Type = "messages_fetched",
                    Message = "Messages fetched successfully.",
                    Messages = messages
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    Type = "chat_not_found",
                    Message = "Chat not found."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(new
                {
                    Type = "no_chat_access",
                    Message = "User does not have access to this chat."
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
        /// Creates a new chat conversation.
        /// </summary>
        public class CreateChatDto
        {
            public string? PartnerId { get; set; }
            public string Message { get; set; }
        }

        /// <summary>
        /// Creates a new chat conversation between the authenticated user and another user.
        /// Can create either a regular chat between client and organizer or a support chat.
        /// </summary>
        /// <param name="createChatDto">Data for creating the chat, including partner ID and initial message.</param>
        /// <returns>The newly created chat conversation.</returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateChat([FromBody] CreateChatDto createChatDto)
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
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });
            var userRole = _userManager.GetRolesAsync(user).Result[0];
            if (!(userRole == "SuperAdmin" || userRole == "Admin" || userRole == "Organizer" || userRole == "Client"))
            {
                return Unauthorized(new
                {
                    Type = "not_authorized_chat",
                    Message = "The account is not authorized to create chats."
                });
            }

            if (createChatDto.Message == null)
            {
                return BadRequest(new
                {
                    Type = "message_required",
                    Message = "Message is required."
                });
            }

            if (createChatDto.PartnerId != null)
            {
                var users = await _context.Users
                    .Include(u => u.Organizer)
                    .ToListAsync();
                var partner = users.FirstOrDefault(u =>
                {
                    if (u.OrganizerId != null && u.Organizer != null)
                        return u.Organizer.Id.ToString() == createChatDto.PartnerId;
                    if (u.OrganizerId == null && u.Organizer == null)
                        return u.Id == createChatDto.PartnerId;
                    return false;
                });
                if (partner == null || partner.IsDeleted)
                    return NotFound(new
                    {
                        Type = "partner_not_found",
                        Message = "The partner was not found."
                    });
                if (partner.Id == userId)
                {
                    return BadRequest(new
                    {
                        Type = "no_self_chat",
                        Message = "You cannot create a chat with yourself."
                    });
                }
                var organizerId = userRole == "Organizer" && user.Organizer != null ? user.Organizer.Id : partner.Organizer?.Id;
                var clientId = userRole == "Client" && user.Organizer == null ? user.Id : partner.Id;
                if (organizerId == null || clientId == null || user.Id == partner.Id)
                {
                    return BadRequest(new
                    {
                        Type = "invalid_partner",
                        Message = "Invalid partner."
                    });
                }
                try
                {
                    var newChat = await _chatService.CreateClientOrganizerChatWithMessage(clientId, organizerId.Value, createChatDto.Message, userId);
                    return Ok(new
                    {
                        Type = "chat_created",
                        Message = "Chat created successfully.",
                        Chat = newChat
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
            else
            {
                try
                {
                    var newChat = await _chatService.CreateSupportChatWithMessage(userId, createChatDto.Message);
                    return Ok(new
                    {
                        Type = "chat_created",
                        Message = "Chat created successfully.",
                        Chat = newChat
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
        }

        /// <summary>
        /// Sends a message in a specific chat conversation.
        /// </summary>
        public class SendMessageDto
        {
            public string MessageText { get; set; }
        }

        /// <summary>
        /// Sends a new message in an existing chat conversation.
        /// Also notifies other chat participants via SignalR.
        /// </summary>
        /// <param name="chatId">The ID of the chat to send the message to.</param>
        /// <param name="sendMessageDto">The message data to send.</param>
        /// <returns>The newly created message.</returns>
        [HttpPost("{chatId}/send-message")]
        public async Task<IActionResult> SendMessage(int chatId, [FromBody] SendMessageDto sendMessageDto)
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
            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains("SuperAdmin") && !roles.Contains("Admin")
                && !roles.Contains("Organizer") && !roles.Contains("Client"))
            {
                return Unauthorized(new
                {
                    Type = "not_authorized_message",
                    Message = "The account is not authorized to send messages."
                });
            }

            try
            {
                var message = await _chatService.AddMessage(chatId, userId, sendMessageDto.MessageText);
                await _chathub.Clients.Group(chatId.ToString()).SendAsync("SendMessage", chatId, sendMessageDto.MessageText);

                return Ok(new
                {
                    Type = "message_sent",
                    Message = "Message sent successfully.",
                    ChatMessage = message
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
        /// Retrieves the count of unread messages for the authenticated user across all chats.
        /// </summary>
        /// <returns>The total number of unread messages.</returns>
        [HttpGet("unread-messages-count")]
        public async Task<IActionResult> GetUnreadMessagesCount()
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
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                return NotFound(new
                {
                    Type = "user_not_found",
                    Message = "The user was not found."
                });
            var userRole = _userManager.GetRolesAsync(user).Result[0];
            if (!(userRole == "SuperAdmin" || userRole == "Admin" || userRole == "Organizer" || userRole == "Client"))
            {
                return BadRequest(new
                {
                    Type = "not_authorized_unread",
                    Message = "The account is not authorized to get unread messages count."
                });
            }
            var unreadMessagesCount = await _chatService.GetUnreadMessagesCount(userId);
            return Ok(new
            {
                Type = "unread_fetched",
                Message = "Unread messages count fetched successfully.",
                UnreadMessagesCount = unreadMessagesCount
            });
        }
    }
}
