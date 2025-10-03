using System.Net.Http.Json;

namespace ATMotors.Web.Services
{
    public class RevenueApiClient
    {
        private readonly HttpClient _http;

        public RevenueApiClient(HttpClient http)
        {
            _http = http;
        }

        // Lấy doanh thu theo khoảng ngày
        public async Task<(decimal total, List<(string Date, decimal Total)> daily)> GetRevenueRangeAsync(DateTime start, DateTime end)
        {
            var url = $"api/revenue/range?start={start:O}&end={end:O}";
            var result = await _http.GetFromJsonAsync<RevenueRangeDto>(url);

            var daily = result?.Daily?.Select(d => (d.Date, d.Total)).ToList()
                        ?? new List<(string, decimal)>();
            return (result?.Total ?? 0m, daily);
        }

        private class RevenueRangeDto
        {
            public decimal Total { get; set; }
            public List<DailyRevenueDto> Daily { get; set; } = new();
        }

        private class DailyRevenueDto
        {
            public string Date { get; set; } = "";
            public decimal Total { get; set; }
        }
    }
}
