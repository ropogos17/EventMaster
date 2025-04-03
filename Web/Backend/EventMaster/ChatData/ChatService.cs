using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EventMaster.ChatData
{
    /// <summary>
    /// Service for managing chat functionality.
    /// </summary>
    public class ChatService
    {
        private readonly EventMasterDbContext _context;
        private readonly UserManager<User> _userManager;

        public ChatService(EventMasterDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Creates a chat between a client and an organizer, and adds a message to the chat.
        /// </summary>
        /// <param name="clientId">The ID of the client.</param>
        /// <param name="organizerId"> The ID of the organizer.</param>
        /// <param name="messageText"> The text of the message to be added.</param>
        /// <param name="senderId"> The ID of the sender.</param>
        /// <returns>A task representing the asynchronous operation, with a Chat object as the result.</returns>
        public async Task<Chat> CreateClientOrganizerChatWithMessage(string clientId, int organizerId, string messageText, string senderId)
        {
            var existingChat = await _context.Chats
                .Where(c => c.ClientId == clientId && c.OrganizerId == organizerId && !c.IsSupport)
                .FirstOrDefaultAsync();
            if (existingChat != null)
            {
                await AddMessage(existingChat.Id, senderId, messageText);
                return existingChat;
            }
            var chat = new Chat
            {
                ClientId = clientId,
                OrganizerId = organizerId,
                IsSupport = false,
                CreatedAt = DateTime.Now
            };
            _context.Chats.Add(chat);
            await _context.SaveChangesAsync();
            await AddMessage(chat.Id, senderId, messageText);
            return chat;
        }
        /// <summary>
        /// Creates a support chat for a user or uses an existing one,
        /// and adds the initial message to the chat.
        /// </summary>
        /// <param name="userId">The ID of the user requesting support.</param>
        /// <param name="message">The content of the initial message.</param>
        /// <returns>The created or existing support chat.</returns>
        public async Task<Chat> CreateSupportChatWithMessage(string userId, string message)
        {
            var organizers = await _context.Organizers
                .Include(o => o.User)
                .ToListAsync();
        
            // Check if the user already has a support chat
            var organizer = organizers.FirstOrDefault(o => o.UserId == userId);
            var existingChat = await _context.Chats
                .Where(c => (c.ClientId == userId || (organizer != null && c.OrganizerId == organizer.Id)) && c.IsSupport)
                .FirstOrDefaultAsync();
        
            if (existingChat != null)
            {
                await AddMessage(existingChat.Id, userId, message);
                return existingChat;
            }
        
            var chat = new Chat
            {
                IsSupport = true,
                CreatedAt = DateTime.Now
            };
        
            if (organizer != null)
            {
                chat.OrganizerId = organizer.Id;
            }
            else
            {
                chat.ClientId = userId;
            }
        
            _context.Chats.Add(chat);
            await _context.SaveChangesAsync();
            await AddMessage(chat.Id, userId, message);
            return chat;
        }

        /// <summary>
        /// Adds a new message to an existing chat.
        /// </summary>
        /// <param name="chatId">The ID of the chat.</param>
        /// <param name="senderId">The ID of the message sender.</param>
        /// <param name="messageText">The content of the message.</param>
        /// <returns>The created message.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the chat or sender is not found.</exception>
        public async Task<Message> AddMessage(int chatId, string senderId, string messageText)
        {
            var chat = await _context.Chats
                .FirstOrDefaultAsync(chat => chat.Id == chatId) ?? throw new KeyNotFoundException("Chat not found");
            var sender = await _userManager.FindByIdAsync(senderId) ?? throw new KeyNotFoundException("Sender not found");
            var message = new Message
            {
                SenderId = senderId,
                ChatId = chatId,
                MessageText = messageText,
                CreatedAt = DateTime.Now
            };

            _context.Messages.Add(message);

            // Update the LastMessageAt timestamp
            _context.Entry(chat).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return message;
        }

        /// <summary>
        /// Retrieves all chats associated with a specific user (either as client or organizer).
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>A collection of chats associated with the user.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the user is not found.</exception>
        public async Task<IEnumerable<Chat>> GetUserChats(string userId)
        {
            var organizers = await _context.Organizers
                .Include(o => o.User)
                .ToListAsync();
            var organizer = organizers.FirstOrDefault(o => o.UserId == userId);
            var query = _context.Chats.AsQueryable();
            if (organizer != null)
            {
                query = query.Where(c => c.OrganizerId == organizer.Id);
            }
            else
            {
                var user = await _userManager.FindByIdAsync(userId) ?? throw new KeyNotFoundException("User not found");
                query = query.Where(c => c.ClientId == user.Id);
            }

            return await query
                .Include(c => c.Organizer)
                .ThenInclude(o => o.User)
                .Include(c => c.Client)
                .Include(c => c.Messages)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves all messages for a specific chat, after verifying user access.
        /// </summary>
        /// <param name="chatId">The ID of the chat.</param>
        /// <param name="userId">The ID of the user attempting to access the messages.</param>
        /// <returns>A collection of messages for the specified chat.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the chat or user is not found.</exception>
        /// <exception cref="UnauthorizedAccessException">Thrown when the user does not have access to the chat.</exception>
        public async Task<IEnumerable<Message>> GetChatMessages(int chatId, string userId)
        {
            var chat = await _context.Chats
                .Include(c => c.Messages)
                .Include(c => c.Organizer)
                .ThenInclude(o => o.User)
                .Include(c => c.Client)
                .FirstOrDefaultAsync(c => c.Id == chatId) ?? throw new KeyNotFoundException("Chat not found");
            var user = await _userManager.FindByIdAsync(userId) ?? throw new KeyNotFoundException("User not found");

            bool hasAccess = false;
            if (chat.ClientId == userId)
            {
                hasAccess = true;
            }
            else if (chat.IsSupport && await _userManager.IsInRoleAsync(user, "Admin"))
            {
                hasAccess = true;
            }
            else if (chat.OrganizerId.HasValue)
            {
                var organizer = await _context.Organizers.FindAsync(chat.OrganizerId.Value);
                if (organizer != null && organizer.UserId == userId)
                {
                    hasAccess = true;
                }
                hasAccess = await _context.Organizers.AnyAsync(o => o.UserId == userId && o.Id == chat.OrganizerId);
            }

            if (!hasAccess)
                throw new UnauthorizedAccessException("User does not have access to this chat");

            return chat.Messages.Select(m => new Message
            {
                Id = m.Id,
                MessageText = m.MessageText,
                SenderId = m.SenderId,
                Sender = m.Sender,
                CreatedAt = m.CreatedAt,
                SeenAt = m.SeenAt
            });
        }

        /// <summary>
        /// Retrieves a list of user IDs with admin privileges.
        /// </summary>
        /// <returns>A collection of user IDs with admin role.</returns>
        public async Task<IEnumerable<string>> GetAdminUserIds()
        {
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole == null)
                return [];

            var adminUsers = await _context.UserRoles
                .Where(ur => ur.RoleId == adminRole.Id)
                .Join(_context.Users,
                    ur => ur.UserId,
                    u => u.Id,
                    (ur, u) => u.Id)
                .ToListAsync();

            return adminUsers;
        }

        /// <summary>
        /// Marks all unread messages in a chat as read for a specific user.
        /// </summary>
        /// <param name="chatId">The ID of the chat.</param>
        /// <param name="userId">The ID of the user who is reading the messages.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task MarkMessagesAsRead(int chatId, string userId)
        {
            var now = DateTime.Now;
            var messages = await _context.Messages
                .Where(m => m.ChatId == chatId && m.SenderId != userId && m.SeenAt == null)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.SeenAt = now;
                _context.Entry(message).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Calculates the total number of unread messages for a specific user across all their chats.
        /// </summary>
        /// <param name="userId">The ID of the user.</param>
        /// <returns>The count of unread messages.</returns>
        /// <exception cref="KeyNotFoundException">Thrown when the user is not found.</exception>
        public async Task<int> GetUnreadMessagesCount(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId) ?? throw new KeyNotFoundException("User not found");
            var chats = await _context.Chats
                .Include(c => c.Messages)
                .Include(c => c.Organizer)
                .ThenInclude(o => o.User)
                .Include(c => c.Client)
                .Where(c => c.ClientId == userId || c.Organizer.User.Id == userId)
                .ToListAsync();
            var unreadMessagesCount = chats
                .Select(c => c.Messages.Count(m => m.SenderId != userId && m.SeenAt == null))
                .Sum();
            return unreadMessagesCount;
        }
    }
}