using ATMotors.Data.Models;
using ATMotors.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly CarApiClient _api;
        public AdminController(CarApiClient api) { _api = api; }

        private bool IsAdmin() => HttpContext.Session.GetString("Role") == "Admin";

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var cars = await _api.GetCarsAsync();
            return View(cars);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Car car)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            await _api.AddCarAsync(car);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            await _api.DeleteCarAsync(id);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var cars = await _api.GetCarsAsync();
            var car = cars.FirstOrDefault(c => c.Id == id);
            if (car == null) return NotFound();

            return View(car);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Car car)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            await _api.UpdateCarAsync(car);
            return RedirectToAction("Index");
        }

    }
}
