using ATMotors.Data.Models;
using ATMotors.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ATMotors.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly FirebaseService _firebase;
        public UsersController(FirebaseService firebase) { _firebase = firebase; }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User login)
        {
            var users = await _firebase.GetAsync<List<User>>("users");
            if (users == null) return Unauthorized();

            var user = users.FirstOrDefault(u =>
                u != null && u.Username == login.Username && u.Password == login.Password);

            return user == null ? Unauthorized() : Ok(user);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User newUser)
        {
            if (string.IsNullOrWhiteSpace(newUser.Username) || string.IsNullOrWhiteSpace(newUser.Password))
                return BadRequest("Thiếu thông tin đăng ký.");

            var users = await _firebase.GetAsync<List<User>>("users") ?? new List<User>();

            if (users.Any(u => u != null && u.Username == newUser.Username))
                return Conflict("Tên đăng nhập đã tồn tại.");

            if (string.IsNullOrEmpty(newUser.Role))
                newUser.Role = "User";

            // thêm user vào cuối mảng
            users.Add(newUser);
            await _firebase.PutAsync("users", users);

            return Ok(newUser);
        }

    }
}
