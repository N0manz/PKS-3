using System;

namespace HttpMonitorApp.Models
{
    public class ServerStats
    {
        public int GetCount { get; set; }

        public int PostCount { get; set; }

        public double AvgResponseTime { get; set; }

        public TimeSpan Uptime { get; set; }
    }
}