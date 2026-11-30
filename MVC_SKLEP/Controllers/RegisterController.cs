using Microsoft.AspNetCore.Mvc;
using MVC_SKLEP.Models;

namespace MVC_SKLEP.Controllers
{
    public class RegisterController : Controller
    {
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model) {
            if (!ModelState.IsValid) 
            {
                return View(model);
            }

            ViewBag.Login = model.Login;
            ViewBag.Message = "Dane formularza przeszły walidację.";

            return View(model);
        }
    }
}
