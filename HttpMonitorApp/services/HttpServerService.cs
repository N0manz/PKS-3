using HttpMonitorApp.Models;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HttpMonitorApp.Services
{
    public class HttpServerService
    {
        private HttpListener _listener;
        private readonly LoggerService _logger;
        private readonly ConcurrentDictionary<Guid, MessageModel> _messages = new();
        private long _totalTime = 0;
        private int _requestCount = 0;
        private readonly ConcurrentDictionary<DateTime, int> _requestsPerMinute = new();

        public int GetCount { get; private set; }
        public int PostCount { get; private set; }
        public DateTime StartTime { get; private set; }

        public ConcurrentBag<LogEntry> Logs { get; } = new();

        public ConcurrentDictionary<DateTime, int> RequestsPerMinute => _requestsPerMinute;

        public HttpServerService(LoggerService logger)
        {
            _logger = logger;
        }

        public void Start(int port)
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://localhost:{port}/");
            _listener.Start();
            StartTime = DateTime.Now;
            _logger.Log($"Server started on {port}");
            Task.Run(ListenLoop);
        }

        private async Task ListenLoop()
        {
            while (_listener.IsListening)
            {
                var context = await _listener.GetContextAsync();
                _ = Task.Run(() => HandleRequest(context));
            }
        }

        private async Task HandleRequest(HttpListenerContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            string method = context.Request.HttpMethod;
            string url = context.Request.Url.ToString();
            string body = "";

            try
            {
                _logger.Log($"Incoming {method} {url}");

                if (method == "GET")
                    await HandleGet(context);
                else if (method == "POST")
                {
                    using var reader = new StreamReader(context.Request.InputStream);
                    body = await reader.ReadToEndAsync();
                    _logger.Log($"POST Body: {body}");
                    await HandlePost(context, body);
                }

                stopwatch.Stop();
                AddMinuteStat();

                _totalTime += stopwatch.ElapsedMilliseconds;
                _requestCount++;

                Logs.Add(new LogEntry
                {
                    Time = DateTime.Now,
                    Method = method,
                    Url = url,
                    StatusCode = 200,
                    DurationMs = stopwatch.ElapsedMilliseconds,
                    Body = body
                });

                _logger.Log($"Completed {method} in {stopwatch.ElapsedMilliseconds} ms");
            }
            catch (Exception ex)
            {
                _logger.Log($"ERROR: {ex.Message}");
            }
        }

        private async Task HandleGet(HttpListenerContext context)
        {
            GetCount++;
            var info = new
            {
                uptime = DateTime.Now - StartTime,
                messages = _messages.Count,
                getRequests = GetCount,
                postRequests = PostCount
            };
            string json = JsonSerializer.Serialize(info);
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            context.Response.ContentType = "application/json";
            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();
        }

        private async Task HandlePost(HttpListenerContext context, string body)
        {
            PostCount++;
            var msg = JsonSerializer.Deserialize<MessageModel>(body);
            msg.Id = Guid.NewGuid();
            msg.CreatedAt = DateTime.Now;
            _messages[msg.Id] = msg;

            string response = JsonSerializer.Serialize(new { id = msg.Id });
            byte[] buffer = Encoding.UTF8.GetBytes(response);
            await context.Response.OutputStream.WriteAsync(buffer);
            context.Response.Close();
        }

        private void AddMinuteStat()
        {
            var minute = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0);
            _requestsPerMinute.AddOrUpdate(minute, 1, (_, v) => v + 1);
        }

        public ServerStats GetStats()
        {
            double avg = 0;
            if (_requestCount > 0)
                avg = _totalTime / (double)_requestCount;

            return new ServerStats
            {
                GetCount = GetCount,
                PostCount = PostCount,
                AvgResponseTime = avg,
                Uptime = DateTime.Now - StartTime
            };
        }
    }
}