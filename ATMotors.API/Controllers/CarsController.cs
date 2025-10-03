using ATMotors.Data.Models;
using ATMotors.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly FirebaseService _firebase;
        public CarsController(FirebaseService firebase) { _firebase = firebase; }

        [HttpGet]
        public async Task<IActionResult> GetCars()
        {
            var list = await _firebase.GetAsync<List<Car>>("Cars");
            if (list == null) return Ok(new List<Car>());

            var cars = list
                .Select((c, i) => { if (c != null) c.Id = i.ToString(); return c; })
                .Where(c => c != null)
                .ToList();

            return Ok(cars);
        }

        [HttpPost]
        public async Task<IActionResult> AddCar([FromBody] Car car)
        {
            var list = await _firebase.GetAsync<List<Car>>("Cars") ?? new List<Car>();
            list.Add(car);
            await _firebase.PutAsync("Cars", list);
            return Ok(car);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCar(int id)
        {
            var list = await _firebase.GetAsync<List<Car>>("Cars");
            if (list == null || id >= list.Count) return NotFound();
            list[id] = null;
            await _firebase.PutAsync("Cars", list);
            return NoContent();
        }
    }
}
