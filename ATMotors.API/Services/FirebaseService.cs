using Newtonsoft.Json;

namespace ATMotors.API.Services
{
    public class FirebaseService
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl = "https://atmotors-9e293-default-rtdb.asia-southeast1.firebasedatabase.app/";

        public FirebaseService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri(_baseUrl);
        }

        public async Task<T?> GetAsync<T>(string path)
        {
            var res = await _http.GetAsync($"{path}.json");
            if (!res.IsSuccessStatusCode) return default;
            var json = await res.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        public async Task PostAsync<T>(string path, T data)
        {
            await _http.PostAsJsonAsync($"{path}.json", data);
        }

        public async Task PutAsync<T>(string path, T data)
        {
            await _http.PutAsJsonAsync($"{path}.json", data);
        }

        public async Task DeleteAsync(string path)
        {
            await _http.DeleteAsync($"{path}.json");
        }
        // Hàm push để Firebase tự sinh key
        public async Task<string?> PushAsync<T>(string path, T data)
        {
            var res = await _http.PostAsJsonAsync($"{path}.json", data);
            if (!res.IsSuccessStatusCode) return null;
            var json = await res.Content.ReadAsStringAsync();
            var obj = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
            return obj?["name"]; // Firebase trả về key mới trong field "name"
        }
    }
}
