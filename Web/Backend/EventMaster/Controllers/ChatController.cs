using EventMaster.ChatData;
using EventMaster.Classes;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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
        private readonly IChatService _chatService;

        public ChatController(
            UserManager<User> userManager,
            ITokenService tokenService,
            EventMasterDbContext context,
            SignInManager<User> signInManager,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager,
            ILogger<AuthController> logger,
            IChatService chatService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _context = context;
            _signInManager = signInManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _logger = logger;
            _chatService = chatService;
        }

        [HttpGet("get")]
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

            var roles = await _userManager.GetRolesAsync(user);
            List<Chat>? chats;
            if (roles.Contains("SuperAdmin"))
            {
                chats = await _context.Set<Chat>().Include(c => c.Client).Include(c => c.Organizer).ToListAsync();
            }
            else if (roles.Contains("Admin"))
            {
                chats = await _context.Set<Chat>().Include(c => c.Client).Include(c => c.Organizer).Where(c => c.IsSupport && (c.Organizer == null || c.Client == null)).ToListAsync();
            }
            else if (roles.Contains("Organizer"))
            {
                chats = await _context.Set<Chat>().Include(c => c.Client).Include(c => c.Organizer).Where(c => c.Organizer != null && c.Organizer.User.Id == user.Id).ToListAsync();
            }
            else if (roles.Contains("Client"))
            {
                chats = await _context.Set<Chat>().Include(c => c.Client).Include(c => c.Organizer).Where(c => c.Client != null && c.Client.Id == user.Id).ToListAsync();
            }
            else
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is not authorized to view chats."
                });
            }
            return Ok(new
            {
                Type = "Success",
                Message = "Chats loaded successfully.",
                Chats = chats.Select(chat => new
                {
                    chat.Id,
                    Client = chat.Client != null ? new
                    {
                        chat.Client.Id,
                        chat.Client.UserName
                    } : null,
                    Organizer = chat.Organizer != null ? new
                    {
                        chat.Organizer.Id,
                        UserId = chat.Organizer.User.Id,
                        chat.Organizer.User.UserName
                    } : null,
                    chat.IsSupport,
                    Messages = chat.Messages.TakeLast(LOAD_MESSAGE_COUNT)
                    .Reverse().Select(m => new
                    {
                        m.Id,
                        m.MessageText,
                        m.CreatedAt,
                        m.SeenAt,
                        Sender = new
                        {
                            m.Sender.Id,
                            m.Sender.UserName
                        }
                    }).ToList()
                })
            });
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateChat([FromBody] string? partnerId)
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
            var userRole = _userManager.GetRolesAsync(user).Result[0];
            if (userRole != "SuperAdmin" || userRole != "Admin" || userRole != "Organizer" || userRole != "Client")
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is not authorized to create chats."
                });
            }

            User? partner = null;
            if (partnerId != null)
            {
                bool isOrganizer = int.TryParse(partnerId, out int organizerId);
                if (isOrganizer)
                {
                    partner = _context.Set<Organizer>().Include(o => o.User).FirstOrDefaultAsync(o => o.Id == organizerId).Result?.User;
                    if (partner == null)
                        return NotFound(new
                        {
                            Type = "NotFound",
                            Message = "The organizer was not found."
                        });
                }
                else
                {
                    partner = await _userManager.FindByIdAsync(partnerId);
                    if (partner == null)
                        return NotFound(new
                        {
                            Type = "NotFound",
                            Message = "The user was not found."
                        });
                }
            }

            var chats = await _context.Chats.ToListAsync();

            var chat = new Chat
            {
                IsSupport = partner == null,
                Client = partner == null ? user : null,
                Organizer = partner == null ? user.Organizer : null
            };
            await _context.Chats.AddAsync(chat);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "Success",
                Message = "Chat created successfully.",
                Chat = new
                {
                    chat.Id,
                    Client = chat.Client != null ? new
                    {
                        chat.Client.Id,
                        chat.Client.UserName
                    } : null,
                    Organizer = chat.Organizer != null ? new
                    {
                        chat.Organizer.Id,
                        UserId = chat.Organizer.User.Id,
                        chat.Organizer.User.UserName
                    } : null,
                    chat.IsSupport,
                    Messages = new List<Message>()
                }
            });
        }

        public class SendMessageDto
        {
            public string MessageText { get; set; }
            public User Sender { get; set; }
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
            var chat = await _context.Set<Chat>().Include(c => c.Messages).FirstOrDefaultAsync(c => c.Id == chatId);
            if (chat == null)
            {
                return NotFound(new
                {
                    Type = "NotFound",
                    Message = "The chat was not found."
                });
            }
            if (chat.Client != null && chat.Client.Id != user.Id && chat.Organizer != null && chat.Organizer.User.Id != user.Id)
            {
                return Unauthorized(new
                {
                    Type = "Unauthorized",
                    Message = "The account is not authorized to send messages to this chat."
                });
            }
            var message = new Message
            {
                MessageText = sendMessageDto.MessageText,
                SenderId = user.Id
            };
            //await _context.Messages.AddAsync(message);
            chat.Messages.Add(message);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Type = "Success",
                Message = "Message sent successfully.",
                MessageData = new
                {
                    message.Id,
                    message.MessageText,
                    message.CreatedAt,
                    message.SeenAt,
                    Sender = new
                    {
                        message.Sender.Id,
                        message.Sender.UserName
                    }
                }
            });
        }
    }
}
