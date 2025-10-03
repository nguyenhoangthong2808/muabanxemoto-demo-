using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
