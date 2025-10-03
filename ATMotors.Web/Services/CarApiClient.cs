using ATMotors.Data.Models;
using System.Net.Http.Json;

namespace ATMotors.Web.Services
{
    public class CarApiClient
    {
        private readonly HttpClient _http;

        public CarApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Car>> GetCarsAsync()
        {
            // gọi API cars
            var res = await _http.GetFromJsonAsync<List<Car>>("api/cars");
            return res ?? new List<Car>();
        }

        public async Task AddCarAsync(Car car)
        {
            await _http.PostAsJsonAsync("api/cars", car);
        }

        public async Task DeleteCarAsync(string id)
        {
            await _http.DeleteAsync($"api/cars/{id}");
        }

        public async Task UpdateCarAsync(Car car)
        {
            await _http.PutAsJsonAsync($"api/cars/{car.Id}", car);
        }

    }
}
