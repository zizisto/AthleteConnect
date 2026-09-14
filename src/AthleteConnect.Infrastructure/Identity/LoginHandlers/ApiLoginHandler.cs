using System.Net.Http.Json;

namespace AthleteConnect.Infrastructure.Identity.LoginHandlers
{
    public class ApiLoginHandler : LoginHandler
    {
        private readonly HttpClient _httpClient;

        public ApiLoginHandler(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public override async Task<bool> HandleAsync(string username, string password)
        {
            var payload = new { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("https://yourapi.com/api/auth/login", payload);

            return response.IsSuccessStatusCode;
        }
    }

}
