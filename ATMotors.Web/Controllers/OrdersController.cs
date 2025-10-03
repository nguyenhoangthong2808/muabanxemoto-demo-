using ATMotors.Data.Models;
using ATMotors.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class OrdersController : Controller
    {
        private readonly OrderApiClient _orderApi;

        public OrdersController(OrderApiClient orderApi)
        {
            _orderApi = orderApi;
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrderItem item)
        {
            var username = HttpContext.Session.GetString("Username");
            if (username == null)
                return RedirectToAction("Login", "Account");

            var order = new Order
            {
                Username = username,
                Items = new List<OrderItem> { item },
                TotalPrice = item.Price * item.Quantity
            };

            await _orderApi.CreateOrderAsync(order);
            TempData["OrderSuccess"] = "Đặt xe thành công!";
            return RedirectToAction("Index", "Cars");
        }

        public async Task<IActionResult> MyOrders()
        {
            var username = HttpContext.Session.GetString("Username");
            if (username == null)
                return RedirectToAction("Login", "Account");

            var allOrders = await _orderApi.GetOrdersAsync();
            var myOrders = allOrders
                .Where(o => o.Username == username)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View("MyOrders", myOrders);
        }

    }

}
