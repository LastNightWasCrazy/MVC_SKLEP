using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_SKLEP.Models;
using System.Collections.Generic;
namespace MVC_SKLEP.Controllers
{
    public class RegisterController : Controller
    {
        private readonly MyDbContext _db;
        public RegisterController(MyDbContext db)
        {
            _db = db;
        }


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

            if (_db.Users.Any(p => p.Login == model.Login)) 
            {
                ModelState.AddModelError(nameof(model.Login), "Login jest już zajęty");
                return View(model);
            }

            if (_db.Users.Any(p => p.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Adres email jest już zajęty");
                return View(model);
            }

            var user = new User
            {
                Login = model.Login,
                Email = model.Email,
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, model.Password1);

            _db.Users.Add(user);
            _db.SaveChanges();



            return RedirectToAction("Login", "Login");
        }
    }
}
