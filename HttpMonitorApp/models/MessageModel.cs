using System;

namespace HttpMonitorApp.Models
{
    public class MessageModel
    {
        public Guid Id { get; set; }

        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}