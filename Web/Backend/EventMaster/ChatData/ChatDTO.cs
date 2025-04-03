using System;
using System.Collections.Generic;

namespace EventMaster.ChatData
{
    /// <summary>
    /// Data Transfer Object for Chat
    /// </summary>
    public class ChatDTO
    {
        public int Id { get; set; }
        public bool IsSupport { get; set; }
        public string ClientId { get; set; }
        public int? OrganizerId { get; set; }
        public string ClientName { get; set; }
        public string OrganizerName { get; set; }
        public MessageDTO LastMessage { get; set; }
        public int UnreadCount { get; set; }
    }

    /// <summary>
    /// Data Transfer Object for Message
    /// </summary>
    public class MessageDTO
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string MessageText { get; set; }
        public DateTime? SeenAt { get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public int ChatId { get; set; }
    }

    /// <summary>
    /// Request model for sending a message
    /// </summary>
    public class SendMessageRequest
    {
        public int ChatId { get; set; }
        public string MessageText { get; set; }
    }

    /// <summary>
    /// Request model for creating a chat
    /// </summary>
    public class CreateChatRequest
    {
        public string ClientId { get; set; }
        public int? OrganizerId { get; set; }
        public bool IsSupport { get; set; }
        public string InitialMessage { get; set; }
    }

    /// <summary>
    /// Request model for marking messages as seen
    /// </summary>
    public class MarkAsSeenRequest
    {
        public int ChatId { get; set; }
    }
}