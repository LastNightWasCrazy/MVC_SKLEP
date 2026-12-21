using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MVC_SKLEP.Models;
using System.Security.Claims;
using System.Threading.Tasks;


namespace MVC_SKLEP.Controllers
{
    public class LoginController : Controller
    {
        private readonly MyDbContext _db;

        public LoginController(MyDbContext db) 
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginViewModel model) {
            if (ModelState.IsValid)
            {
                var user = _db.Users.FirstOrDefault(p => p.Login == model.Login);
                if (user == null) {
                    ModelState.AddModelError(nameof(model.Login), "Nieprawidłowy login lub hasło");
                    return View(model);
                }

                var hasher = new PasswordHasher<User>();
                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);

                if (result == PasswordVerificationResult.Failed){
                    ModelState.AddModelError(nameof(model.Login), "Nieprawidłowy login lub hasło");
                    return View(model);
                }



                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Login),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                };
                var claimsIdentity = new ClaimsIdentity(claims, "cookie");
                await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(claimsIdentity));
                return RedirectToAction("Index", "Home");


            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> LogOut() { 
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
