using ATMotors.Data.Models;
using ATMotors.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarApiClient _carApi;

        public CarsController(CarApiClient carApi)
        {
            _carApi = carApi;
        }

        //action details
        public async Task<IActionResult> Details(string id)
        {
            var cars = await _carApi.GetCarsAsync();
            var car = cars.FirstOrDefault(c => c.Id == id);
            if (car == null) return NotFound();
            return View(car);
        }

        // GET: /Cars
        public async Task<IActionResult> Index()
        {
            var cars = await _carApi.GetCarsAsync();
            return View(cars);
        }

        // GET: /Cars/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Cars/Create
        [HttpPost]
        public async Task<IActionResult> Create(Car car)
        {
            if (ModelState.IsValid)
            {
                await _carApi.AddCarAsync(car);
                return RedirectToAction(nameof(Index));
            }
            return View(car);
        }

        // GET: /Cars/Delete/{id}
        public async Task<IActionResult> Delete(string id)
        {
            await _carApi.DeleteCarAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
