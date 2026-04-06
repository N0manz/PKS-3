using HttpMonitorApp.ViewModels;
using System.Windows;

namespace HttpMonitorApp
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel vm = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = vm;
        }

        private void StartServer_Click(object sender, RoutedEventArgs e) => vm.StartServer();

        private async void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            string method = ((System.Windows.Controls.ComboBoxItem)MethodBox.SelectedItem).Content.ToString();
            await vm.SendRequest(method);
        }
    }
}