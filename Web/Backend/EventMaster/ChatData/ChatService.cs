using EventMaster.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using EventMaster.Data;
using Microsoft.AspNetCore.Identity;

namespace EventMaster.ChatData
{
    public interface IChatService
    {
        Task<ChatDTO> CreateChatAsync(CreateChatRequest request, string currentUserId);
        Task<MessageDTO> SendMessageAsync(SendMessageRequest request, string senderId);
        Task<List<MessageDTO>> GetChatMessagesAsync(int chatId);
        Task<List<ChatDTO>> GetUserChatsAsync(string userId);
        Task<List<ChatDTO>> GetOrganizerChatsAsync(int organizerId);
        Task MarkMessagesAsSeenAsync(MarkAsSeenRequest request, string currentUserId);
        Task<ChatDTO> GetChatByIdAsync(int chatId);
    }

    public class ChatService : IChatService
    {
        private readonly EventMasterDbContext _context;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly UserManager<User> _userManager;

        public ChatService(
            EventMasterDbContext context, 
            IHubContext<ChatHub> hubContext,
            UserManager<User> userManager)
        {
            _context = context;
            _hubContext = hubContext;
            _userManager = userManager;
        }

        public async Task<ChatDTO> CreateChatAsync(CreateChatRequest request, string currentUserId)
        {
            // Validate that the current user is either the client or the organizer
            if (request.ClientId != currentUserId && 
                !await IsUserOrganizerAsync(currentUserId, request.OrganizerId))
            {
                throw new UnauthorizedAccessException("You cannot create this chat.");
            }

            var chat = new Chat
            {
                IsSupport = request.IsSupport,
                ClientId = request.ClientId,
                OrganizerId = request.OrganizerId,
                Messages = new List<Message>()
            };

            _context.Chats.Add(chat);
            await _context.SaveChangesAsync();

            // If there's an initial message, add it
            if (!string.IsNullOrEmpty(request.InitialMessage))
            {
                var message = new Message
                {
                    MessageText = request.InitialMessage,
                    SenderId = currentUserId,
                    ChatId = chat.Id,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
            }

            // Fetch the complete chat
            return await GetChatByIdAsync(chat.Id);
        }

        public async Task<MessageDTO> SendMessageAsync(SendMessageRequest request, string senderId)
        {
            var chat = await _context.Chats
                .Include(c => c.Client)
                .Include(c => c.Organizer)
                .FirstOrDefaultAsync(c => c.Id == request.ChatId);

            if (chat == null)
                throw new KeyNotFoundException("Chat not found");

            // Verify the sender is part of this chat
            if (chat.ClientId != senderId && 
                (chat.Organizer == null || chat.Organizer.UserId != senderId))
                throw new UnauthorizedAccessException("You cannot send messages in this chat");

            var message = new Message
            {
                MessageText = request.MessageText,
                SenderId = senderId,
                ChatId = request.ChatId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // Get sender details
            var sender = await _userManager.FindByIdAsync(senderId);
            if (sender == null)
                throw new KeyNotFoundException("Sender not found");

            var messageDto = new MessageDTO
            {
                Id = message.Id,
                ChatId = message.ChatId,
                CreatedAt = message.CreatedAt,
                MessageText = message.MessageText,
                SeenAt = message.SeenAt,
                SenderId = message.SenderId,
                SenderName = sender.UserName
            };

            // Notify recipients through SignalR
            string recipientId = chat.ClientId == senderId ? 
                (chat.Organizer?.UserId ?? "") : 
                chat.ClientId;

            if (!string.IsNullOrEmpty(recipientId))
            {
                await _hubContext.Clients.Group(recipientId)
                    .SendAsync("ReceiveMessage", messageDto);
            }

            return messageDto;
        }

        public async Task<List<MessageDTO>> GetChatMessagesAsync(int chatId)
        {
            var messages = await _context.Messages
                .Where(m => m.ChatId == chatId)
                .Include(m => m.Sender)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            return messages.Select(m => new MessageDTO
            {
                Id = m.Id,
                ChatId = m.ChatId,
                CreatedAt = m.CreatedAt,
                MessageText = m.MessageText,
                SeenAt = m.SeenAt,
                SenderId = m.SenderId,
                SenderName = m.Sender.UserName
            }).ToList();
        }

        public async Task<List<ChatDTO>> GetUserChatsAsync(string userId)
        {
            var chats = await _context.Chats
                .Where(c => c.ClientId == userId)
                .Include(c => c.Client)
                .Include(c => c.Organizer)
                .Include(c => c.Organizer.User)
                .Include(c => c.Messages)
                .ToListAsync();

            return await MapChatsToDTOs(chats, userId);
        }

        public async Task<List<ChatDTO>> GetOrganizerChatsAsync(int organizerId)
        {
            var organizer = await _context.Organizers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == organizerId);

            if (organizer == null)
                throw new KeyNotFoundException("Organizer not found");

            var chats = await _context.Chats
                .Where(c => c.OrganizerId == organizerId)
                .Include(c => c.Client)
                .Include(c => c.Organizer)
                .Include(c => c.Messages)
                .ToListAsync();

            return await MapChatsToDTOs(chats, organizer.UserId);
        }

        public async Task MarkMessagesAsSeenAsync(MarkAsSeenRequest request, string currentUserId)
        {
            var chat = await _context.Chats
                .FirstOrDefaultAsync(c => c.Id == request.ChatId);

            if (chat == null)
                throw new KeyNotFoundException("Chat not found");

            // Check if user is part of this chat
            if (chat.ClientId != currentUserId && 
                (chat.Organizer == null || chat.Organizer.UserId != currentUserId))
                throw new UnauthorizedAccessException("You don't have access to this chat");

            var unreadMessages = await _context.Messages
                .Where(m => m.ChatId == request.ChatId && 
                       m.SenderId != currentUserId && 
                       m.SeenAt == null)
                .ToListAsync();

            var now = DateTime.UtcNow;
            foreach (var message in unreadMessages)
            {
                message.SeenAt = now;
            }

            await _context.SaveChangesAsync();

            // Notify the sender that their messages have been seen
            if (unreadMessages.Any())
            {
                string senderId = unreadMessages.First().SenderId;
                await _hubContext.Clients.Group(senderId)
                    .SendAsync("MessagesSeen", request.ChatId, now);
            }
        }

        public async Task<ChatDTO> GetChatByIdAsync(int chatId)
        {
            var chat = await _context.Chats
                .Include(c => c.Client)
                .Include(c => c.Organizer)
                .Include(c => c.Organizer.User)
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == chatId);

            if (chat == null)
                throw new KeyNotFoundException("Chat not found");

            var lastMessage = chat.Messages
                .OrderByDescending(m => m.CreatedAt)
                .FirstOrDefault();

            MessageDTO lastMessageDto = null;
            if (lastMessage != null)
            {
                var sender = await _userManager.FindByIdAsync(lastMessage.SenderId);
                lastMessageDto = new MessageDTO
                {
                    Id = lastMessage.Id,
                    ChatId = lastMessage.ChatId,
                    CreatedAt = lastMessage.CreatedAt,
                    MessageText = lastMessage.MessageText,
                    SeenAt = lastMessage.SeenAt,
                    SenderId = lastMessage.SenderId,
                    SenderName = sender.UserName
                };
            }

            return new ChatDTO
            {
                Id = chat.Id,
                IsSupport = chat.IsSupport,
                ClientId = chat.ClientId,
                OrganizerId = chat.OrganizerId,
                ClientName = chat.Client != null ? chat.Client.UserName : "",
                OrganizerName = chat.Organizer?.User != null ? 
                    chat.Organizer.User.UserName : "",
                LastMessage = lastMessageDto,
                UnreadCount = 0
            };
        }

        private async Task<List<ChatDTO>> MapChatsToDTOs(List<Chat> chats, string currentUserId)
        {
            var result = new List<ChatDTO>();
            
            foreach (var chat in chats)
            {
                var lastMessage = chat.Messages
                    .OrderByDescending(m => m.CreatedAt)
                    .FirstOrDefault();

                MessageDTO lastMessageDto = null;
                if (lastMessage != null)
                {
                    var sender = await _userManager.FindByIdAsync(lastMessage.SenderId);
                    lastMessageDto = new MessageDTO
                    {
                        Id = lastMessage.Id,
                        ChatId = lastMessage.ChatId,
                        CreatedAt = lastMessage.CreatedAt,
                        MessageText = lastMessage.MessageText,
                        SeenAt = lastMessage.SeenAt,
                        SenderId = lastMessage.SenderId,
                        SenderName = sender.UserName
                    };
                }

                int unreadCount = chat.Messages.Count(m => 
                    m.SenderId != currentUserId && m.SeenAt == null);

                result.Add(new ChatDTO
                {
                    Id = chat.Id,
                    IsSupport = chat.IsSupport,
                    ClientId = chat.ClientId,
                    OrganizerId = chat.OrganizerId,
                    ClientName = chat.Client != null ? chat.Client.UserName : "",
                    OrganizerName = chat.Organizer?.User != null ? 
                        chat.Organizer.User.UserName : "",
                    LastMessage = lastMessageDto,
                    UnreadCount = unreadCount
                });
            }

            return result;
        }

        private async Task<bool> IsUserOrganizerAsync(string userId, int? organizerId)
        {
            if (!organizerId.HasValue)
                return false;

            var organizer = await _context.Organizers
                .FirstOrDefaultAsync(o => o.Id == organizerId.Value);

            return organizer != null && organizer.UserId == userId;
        }
    }
}