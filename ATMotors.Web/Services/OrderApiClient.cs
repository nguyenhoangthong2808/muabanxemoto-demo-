using ATMotors.Data.Models;
using System.Net.Http.Json;

namespace ATMotors.Web.Services
{
    public class OrderApiClient
    {
        private readonly HttpClient _http;

        public OrderApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Order>> GetOrdersAsync()
        {
            var res = await _http.GetFromJsonAsync<List<Order>>("api/orders");
            return res ?? new List<Order>();
        }

        public async Task CreateOrderAsync(Order order)
        {
            await _http.PostAsJsonAsync("api/orders", order);
        }

        public async Task ConfirmOrderAsync(string key)
        {
            await _http.PutAsync($"api/orders/{key}/confirm", null);
        }
        public async Task DeliverOrderAsync(string key)
        {
            await _http.PutAsync($"api/orders/{key}/deliver", null);
        }
    }
}
