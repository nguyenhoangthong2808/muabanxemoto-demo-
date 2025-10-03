using ATMotors.Data.Models;
using ATMotors.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserApiClient _userApi;
        public AccountController(UserApiClient userApi) { _userApi = userApi; }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _userApi.LoginAsync(username, password);
            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", user.Role);
            return RedirectToAction("Index", "Cars");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(User user, string confirmPassword)
        {
            if (user.Password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View(user);
            }

            var result = await _userApi.RegisterAsync(user);
            if (result == null)
            {
                ViewBag.Error = "Đăng ký thất bại. Tên đăng nhập có thể đã tồn tại.";
                return View(user);
            }

            TempData["RegisterSuccess"] = "Đăng ký thành công! Bạn có thể đăng nhập ngay.";
            return RedirectToAction("Login");
        }
    }
}
