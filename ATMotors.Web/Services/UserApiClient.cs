using ATMotors.Data.Models;

namespace ATMotors.Web.Services
{
    public class UserApiClient
    {
        private readonly HttpClient _http;
        public UserApiClient(HttpClient http) { _http = http; }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var res = await _http.PostAsJsonAsync("api/users/login", new User
            {
                Username = username,
                Password = password
            });

            return res.IsSuccessStatusCode
                ? await res.Content.ReadFromJsonAsync<User>()
                : null;
        }

        public async Task<User?> RegisterAsync(User user)
        {
            var res = await _http.PostAsJsonAsync("api/users/register", user);
            return res.IsSuccessStatusCode
                ? await res.Content.ReadFromJsonAsync<User>()
                : null;
        }
    }
}
