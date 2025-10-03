using ATMotors.Data.Models;
using ATMotors.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly FirebaseService _firebase;
        public OrdersController(FirebaseService firebase) { _firebase = firebase; }

        //  Lấy danh sách đơn hàng
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var dict = await _firebase.GetAsync<Dictionary<string, Order>>("orders");
            if (dict == null) return Ok(new List<Order>());

            foreach (var kv in dict)
            {
                kv.Value.FirebaseKey = kv.Key;
            }

            return Ok(dict.Values);
        }

        //  Tạo đơn hàng mới
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] Order order)
        {
            // Gán thời gian tạo để dễ hiển thị
            order.CreatedAt = DateTime.Now;

            await _firebase.PostAsync("orders", order);
            return Ok(order);
        }

        // Xác nhận đơn
        [HttpPut("{key}/confirm")]
        public async Task<IActionResult> ConfirmOrder(string key)
        {
            var dict = await _firebase.GetAsync<Dictionary<string, Order>>("orders");
            if (dict == null || !dict.ContainsKey(key)) return NotFound();

            dict[key].IsConfirmed = true;
            await _firebase.PutAsync($"orders/{key}", dict[key]);

            return Ok(dict[key]);
        }

        
        [HttpPut("{key}/deliver")]
        public async Task<IActionResult> DeliverOrder(string key)
        {
            var dict = await _firebase.GetAsync<Dictionary<string, Order>>("orders");
            if (dict == null || !dict.ContainsKey(key)) return NotFound();

            var order = dict[key];
            order.IsDelivered = true;

            //  Cập nhật tổng doanh thu
            var revenue = await _firebase.GetAsync<decimal?>("revenue") ?? 0m;
            revenue += order.TotalPrice;
            await _firebase.PutAsync("revenue", revenue);

            //  Cập nhật doanh thu theo ngày
            var revenueByDate = await _firebase.GetAsync<Dictionary<string, decimal>>("revenue_by_date")
                                ?? new Dictionary<string, decimal>();
            var dateKey = order.CreatedAt.ToString("yyyy-MM-dd");

            if (revenueByDate.ContainsKey(dateKey))
                revenueByDate[dateKey] += order.TotalPrice;
            else
                revenueByDate[dateKey] = order.TotalPrice;

            await _firebase.PutAsync("revenue_by_date", revenueByDate);

            // Cập nhật đơn hàng
            await _firebase.PutAsync($"orders/{key}", order);

            return Ok(order);
        }
    }
}
