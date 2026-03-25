using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private static List<User> users = new List<User>();

        private readonly JwtService _jwt;

        public AuthController(JwtService jwt)
        {
            _jwt = jwt;
        }

        // REGISTER
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if (users.Any(x => x.Username == user.Username))
                return BadRequest("User already exists");

            users.Add(user);

            return Ok("User registered");
        }

        // LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginModel login)
        {
            var user = users.FirstOrDefault(x =>
                x.Username == login.Username &&
                x.Password == login.Password);

            if (user == null)
                return Unauthorized();

            var token = _jwt.GenerateToken(user.Username, user.Role);

            return Ok(new { token });
        }
    }
}