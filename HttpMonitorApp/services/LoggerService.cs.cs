using System;
using System.IO;

namespace HttpMonitorApp.Services
{
    public class LoggerService
    {
        private readonly string _file = "logs.txt";

        public Action<string> OnLog;

        public void Log(string text)
        {
            string message =
                $"[{DateTime.Now}] {text}";

            OnLog?.Invoke(message);

            File.AppendAllText(
                _file,
                message + Environment.NewLine);
        }
    }
}