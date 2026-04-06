using HttpMonitorApp.Models;
using HttpMonitorApp.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace HttpMonitorApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly LoggerService _logger = new();
        private readonly HttpServerService _server;
        private readonly HttpClientService _client = new();

        public ObservableCollection<string> AllLogs { get; } = new();
        public ObservableCollection<string> FilteredLogs { get; } = new();
        public ObservableCollection<ServerStats> StatsTable { get; } = new();

        private string _port = "8080";
        public string Port { get => _port; set { _port = value; OnPropertyChanged(); } }

        private string _url = "http://localhost:8080/";
        public string Url { get => _url; set { _url = value; OnPropertyChanged(); } }

        private string _requestBody = "{ \"message\": \"Hello\" }";
        public string RequestBody { get => _requestBody; set { _requestBody = value; OnPropertyChanged(); } }

        private string _responseText;
        public string ResponseText { get => _responseText; set { _responseText = value; OnPropertyChanged(); } }

        private string _selectedFilter = "ALL";
        public string SelectedFilter { get => _selectedFilter; set { _selectedFilter = value; ApplyFilter(); OnPropertyChanged(); } }

        // График нагрузки
        public ObservableCollection<int> LoadValues { get; set; } = new();
        public ISeries[] LoadSeries { get; set; }
        public List<string> LoadLabels { get; set; } = new();

        public MainViewModel()
        {
            LoadSeries = new ISeries[]
        {
            new ColumnSeries<int> { Values = LoadValues.ToArray() }
        };
            _server = new HttpServerService(_logger);

            _logger.OnLog += log =>
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    AllLogs.Add(log);
                    ApplyFilter();
                });
            };

            StartTimer();
        }

        public void UpdateLoadChart(Dictionary<string, int> data)
        {
            LoadValues.Clear();
            foreach (var v in data.Values)
                LoadValues.Add(v);

            LoadSeries = new ISeries[]
            {
            new ColumnSeries<int> { Values = LoadValues.ToArray() }
            };
            OnPropertyChanged(nameof(LoadSeries));
        }

        public void StartServer()
        {
            try
            {
                int port = int.Parse(Port);
                _server.Start(port);
            }
            catch (Exception ex)
            {
                ResponseText = "Server start error: " + ex.Message;
            }
        }

        public async Task SendRequest(string method)
        {
            try
            {
                if (method == "GET")
                    ResponseText = await _client.SendGetAsync(Url);
                else
                    ResponseText = await _client.SendPostAsync(Url, RequestBody);
            }
            catch (Exception ex)
            {
                ResponseText = "ERROR: " + ex.Message;
            }
        }

        private void StartTimer()
        {
            DispatcherTimer timer = new() { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (s, e) =>
            {
                UpdateStats();
                UpdateLoadChart();
            };
            timer.Start();
        }

        private void UpdateStats()
        {
            var stats = _server.GetStats();
            StatsTable.Clear();
            StatsTable.Add(stats);
        }

        private void ApplyFilter()
        {
            FilteredLogs.Clear();
            foreach (var log in AllLogs)
            {
                if (SelectedFilter == "ALL" || log.Contains(SelectedFilter))
                    FilteredLogs.Add(log);
            }
        }

        private void UpdateLoadChart()
        {
            if (_server.RequestsPerMinute.Count == 0) return;

            var last10 = _server.RequestsPerMinute.OrderBy(kv => kv.Key).TakeLast(10).ToList();
            LoadLabels = last10.Select(kv => kv.Key.ToString("HH:mm")).ToList();
            LoadValues.Clear();
            foreach (var kv in last10) LoadValues.Add(kv.Value);
            LoadSeries = new ISeries[] { new ColumnSeries<int> { Values = LoadValues.ToArray() } };
            OnPropertyChanged(nameof(LoadSeries));
            OnPropertyChanged(nameof(LoadLabels));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string name = "") => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}