using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HttpMonitorApp.Services
{
    public class HttpClientService
    {
        private readonly HttpClient _client =
            new();

        public async Task<string>
            SendGetAsync(string url)
        {
            var response =
                await _client.GetAsync(url);

            return await response.Content
                .ReadAsStringAsync();
        }

        public async Task<string>
            SendPostAsync(
                string url,
                string json)
        {
            var content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _client.PostAsync(
                    url,
                    content);

            return await response.Content
                .ReadAsStringAsync();
        }
    }
}