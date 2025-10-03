using ATMotors.Data.Models;
using ATMotors.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class AdminOrdersController : Controller
    {
        private readonly OrderApiClient _orderApi;

        public AdminOrdersController(OrderApiClient orderApi)
        {
            _orderApi = orderApi;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var orders = await _orderApi.GetOrdersAsync();
            return View(orders.OrderByDescending(o => o.CreatedAt).ToList());
        }

        public async Task<IActionResult> Confirm(string key)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            await _orderApi.ConfirmOrderAsync(key);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Deliver(string key)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            await _orderApi.DeliverOrderAsync(key);
            return RedirectToAction("Index");
        }
    }
}
