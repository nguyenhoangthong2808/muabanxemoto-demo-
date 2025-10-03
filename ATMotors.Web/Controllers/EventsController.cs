using Microsoft.AspNetCore.Mvc;
using ATMotors.Data.Models; 

namespace ATMotors.Web.Controllers
{
    public class EventsController : Controller
    {

        private static readonly List<Event> Events = new()
        {
            new Event
            {
                Id = "1",
                Title = "Triển lãm mô tô 2025",
                Description = "Triển lãm ô tô toàn quốc với sự góp mặt của nhiều hãng xe nổi tiếng.",
                ImageUrl = "/images/events/event1.png",
                StartDate = new DateTime(2025, 10, 15),
                Location = "Trung tâm Hội nghị Quốc gia"
            },
            new Event
            {
                Id = "2",
                Title = "Ngày hội lái thử xe mới",
                Description = "Khách hàng được trải nghiệm trực tiếp các dòng xe mới nhất của AT Motors.",
                ImageUrl = "/images/events/event2.png",
                StartDate = new DateTime(2025, 10, 22),
                Location = "Showroom AT Motors – Hà Nội"
            },
            new Event
            {
                Id = "3",
                Title = "Lễ ra mắt dòng xe SUV",
                Description = "Giới thiệu dòng xe  mới với nhiều công nghệ hiện đại.",
                ImageUrl = "/images/events/event3.png",
                StartDate = new DateTime(2025, 11, 5),
                Location = "TP. Hồ Chí Minh"
            }
        };

        public IActionResult Index()
        {
            return View(Events);
        }

        public IActionResult Details(string id)
        {
            var ev = Events.FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }
    }
}
