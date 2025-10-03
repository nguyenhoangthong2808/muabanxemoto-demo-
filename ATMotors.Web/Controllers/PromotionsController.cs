using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class PromotionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
