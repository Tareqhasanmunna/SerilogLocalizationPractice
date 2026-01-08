using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Localization;

namespace SerilogLocalizationPractice.Controllers
{
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        private readonly IStringLocalizer<AuthController> _localizer;
        public AuthController(ILogger<AuthController> logger, IStringLocalizer<AuthController> localizer)
        {
            _logger = logger;
            _localizer = localizer;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if(email == "admin@google.com" && password == "1234") {
                _logger.LogInformation(_localizer["Login Done"], email);
                return RedirectToAction("Index", "Home");

            }
            _logger.LogWarning(_localizer["failed"],email);

            ViewBag.Error = _localizer["Invalid credentials"];
            return View();
        }
    }
}
