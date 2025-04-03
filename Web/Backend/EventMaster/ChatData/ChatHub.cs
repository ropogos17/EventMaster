using EventMaster.ChatData;
using EventMaster.Data;
using EventMaster.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EventMaster.ChatData
{
    /// <summary>
    /// SignalR hub for handling chat messages and connections.
    /// </summary>
    public class ChatHub : Hub
    {
        private readonly ChatService _chatService;
        private readonly EventMasterDbContext _context;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(ChatService chatService, EventMasterDbContext context, ILogger<ChatHub> logger)
        {
            _chatService = chatService;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Called when a new connection is established.
        /// </summary>
        /// <returns> A task representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user ID is not found in claims or when the user is not found or deleted.</exception>
        public override async Task OnConnectedAsync()
        {
            string userId = Context.UserIdentifier ?? throw new InvalidOperationException("User ID not found in claims.");
            var user = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                throw new InvalidOperationException("User not found or deleted.");

            Clients.User(userId).SendAsync("Connected", Context.ConnectionId);
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Called when a connection is disconnected.
        /// </summary>
        /// <param name="exception"> The exception that caused the disconnection, if any.</param>
        /// <returns> A task representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user ID is not found in claims or when the user is not found or deleted.</exception>
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            string userId = Context.UserIdentifier ?? throw new InvalidOperationException("User ID not found in claims.");
            var user = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                throw new InvalidOperationException("User not found or deleted.");

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Sends a message to the specified chat.
        /// </summary>
        /// <param name="chatId"> The ID of the chat to send the message to.</param>
        /// <param name="message"> The message to send.</param>
        /// <returns> A task representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user ID is not found in claims or when the user is not found or deleted.</exception>
        public async Task SendMessage(int chatId, string message)
        {
            string senderId = Context.UserIdentifier ?? throw new InvalidOperationException("User ID not found in claims.");
            var user = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == senderId);
            if (user == null || user.IsDeleted)
                throw new InvalidOperationException("User not found or deleted.");

            // Save message to database
            var savedMessage = await _chatService.AddMessage(chatId, senderId, message);

            // Get the chat to determine recipients
            var chat = await _context.Chats.FindAsync(chatId);

            if (chat == null)
                return;

            if (chat.IsSupport)
            {
                // If it's a support chat, send to all admins + the non-admin participant
                var adminIds = await _chatService.GetAdminUserIds();

                foreach (var adminId in adminIds)
                {
                    await Clients.Group(adminId).SendAsync("ReceiveMessage", chatId, senderId, message, savedMessage.Id, savedMessage.CreatedAt);
                }

                // Also send to the client/organizer who's not an admin
                string nonAdminId = chat.ClientId;
                if (string.IsNullOrEmpty(nonAdminId) && chat.OrganizerId.HasValue)
                {
                    var organizer = await _context.Organizers.FindAsync(chat.OrganizerId.Value);
                    if (organizer != null)
                        nonAdminId = organizer.UserId;
                }

                if (!string.IsNullOrEmpty(nonAdminId) && !adminIds.Contains(nonAdminId))
                {
                    await Clients.Group(nonAdminId).SendAsync("ReceiveMessage", chatId, senderId, message, savedMessage.Id, savedMessage.CreatedAt);
                }
            }
            else
            {
                // For one-to-one chat, send to both participants
                if (!string.IsNullOrEmpty(chat.ClientId))
                {
                    await Clients.Group(chat.ClientId).SendAsync("ReceiveMessage", chatId, senderId, message, savedMessage.Id, savedMessage.CreatedAt);
                }

                if (chat.OrganizerId.HasValue)
                {
                    var organizer = await _context.Organizers.FindAsync(chat.OrganizerId.Value);
                    if (organizer != null && !string.IsNullOrEmpty(organizer.UserId))
                    {
                        await Clients.Group(organizer.UserId).SendAsync("ReceiveMessage", chatId, senderId, message, savedMessage.Id, savedMessage.CreatedAt);
                    }
                }
            }
        }

        /// <summary>
        /// Joins a chat group.
        /// </summary>
        /// <param name="chatId"> The ID of the chat to join.</param>
        /// <returns> A task representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user ID is not found in claims or when the user is not found or deleted.</exception>
        public async Task JoinChat(int chatId)
        {
            string userId = Context.UserIdentifier ?? throw new InvalidOperationException("User ID not found in claims.");
            var user = await _context.Users
                .Include(u => u.Organizer)
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null || user.IsDeleted)
                throw new InvalidOperationException("User not found or deleted.");

            // Mark messages as read when user joins the chat
            await _chatService.MarkMessagesAsRead(chatId, userId);

            // Notify the client that they have joined
            await Clients.Caller.SendAsync("JoinedChat", chatId);
        }
    }
}