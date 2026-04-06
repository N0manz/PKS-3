using System;

namespace HttpMonitorApp.Models
{
    public class LogEntry
    {
        public DateTime Time { get; set; }

        public string Method { get; set; }

        public string Url { get; set; }

        public int StatusCode { get; set; }

        public long DurationMs { get; set; }

        public string Body { get; set; }
    }
}