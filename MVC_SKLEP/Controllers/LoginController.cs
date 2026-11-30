using Microsoft.AspNetCore.Mvc;
using MVC_SKLEP.Models;

namespace MVC_SKLEP.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Login(LoginViewModel model) {
            if (!ModelState.IsValid) {
                return View(model);
            }

            return View(model);
        }
    }
}
