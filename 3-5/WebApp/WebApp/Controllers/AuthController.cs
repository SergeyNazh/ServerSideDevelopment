using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using WebApp.Models.Auth;
using WebApp.Services;

namespace WebApp.Controllers
{
    [Route("[controller]")]
    public class AuthController : Controller
    {
        [HttpGet("register")]
        [ActionName("Register")]
        public IActionResult Register()
            => View("Register");

        [HttpGet("login")]
        [ActionName("Login")]
        public IActionResult Login()
            => View("Login");

        [RequireAntiforgeryToken]
        [HttpPost("register")]
        [ActionName("Register")]
        public async Task<IActionResult> RegisterAsync(
            [FromForm] RegisterModel registerModel,
            [FromServices] IUserService userService,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View("Register");

            var registerResult = await userService.RegisterAsync(
                registerModel.Name,
                registerModel.Email,
                registerModel.Password,
                cancellationToken);

            if (!registerResult)
            {
                ModelState.AddModelError(string.Empty, registerResult.ErrorMessage!);
                return View("Register");
            }

            return RedirectToAction("Index", "Articles");
        }

        [RequireAntiforgeryToken]
        [HttpPost("login")]
        [ActionName("Login")]
        public async Task<IActionResult> LoginAsync(
            [FromForm] LoginModel loginModel,
            [FromServices] IUserService userService,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View("Login");

            var loginResult = await userService.LoginAsync(
                loginModel.Email,
                loginModel.Password,
                cancellationToken);

            if (!loginResult)
            {
                ModelState.AddModelError(string.Empty, loginResult.ErrorMessage!);
                return View("Login");
            }

            return RedirectToAction("Index", "Articles");
        }

        [HttpGet("logout")]
        [ActionName("Logout")]
        public async Task<IActionResult> LogoutAsync(
            [FromServices] IUserService userService,
            CancellationToken cancellationToken)
        {
            if (User.Identity?.IsAuthenticated == true)
                await userService.ExitAsync();

            return RedirectToAction("Index", "Articles");
        }
    }
}
