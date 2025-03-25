using System;
using System.Collections.Generic;

namespace EventMaster.ChatData
{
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

    public class SendMessageRequest
    {
        public int ChatId { get; set; }
        public string MessageText { get; set; }
    }

    public class CreateChatRequest
    {
        public string ClientId { get; set; }
        public int? OrganizerId { get; set; }
        public bool IsSupport { get; set; }
        public string InitialMessage { get; set; }
    }

    public class MarkAsSeenRequest
    {
        public int ChatId { get; set; }
    }
}