using ATMotors.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RevenueController : ControllerBase
    {
        private readonly FirebaseService _firebase;

        public RevenueController(FirebaseService firebase)
        {
            _firebase = firebase;
        }

        //  Lấy toàn bộ revenue_by_date
        [HttpGet("bydate")]
        public async Task<ActionResult<Dictionary<string, decimal>>> GetRevenueByDate()
        {
            var data = await _firebase.GetAsync<Dictionary<string, decimal>>("revenue_by_date");
            return Ok(data ?? new Dictionary<string, decimal>());
        }

        //  Lọc theo khoảng ngày
        [HttpGet("range")]
        public async Task<ActionResult<object>> GetRevenueRange(DateTime start, DateTime end)
        {
            var data = await _firebase.GetAsync<Dictionary<string, decimal>>("revenue_by_date")
                       ?? new Dictionary<string, decimal>();

            // Lọc các ngày nằm trong khoảng
            var filtered = data
                .Where(kv =>
                {
                    if (DateTime.TryParse(kv.Key, out var date))
                        return date.Date >= start.Date && date.Date <= end.Date;
                    return false;
                })
                .OrderBy(kv => kv.Key)
                .ToList();

            var total = filtered.Sum(f => f.Value);

            return Ok(new
            {
                total,
                daily = filtered.Select(f => new { Date = f.Key, Total = f.Value })
            });
        }
    }
}
