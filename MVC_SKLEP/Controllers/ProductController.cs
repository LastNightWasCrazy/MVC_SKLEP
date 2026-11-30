using Microsoft.AspNetCore.Mvc;
using MVC_SKLEP.Models;

namespace MVC_SKLEP.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(ProductViewModel model)
        {
            ViewBag.ProductName = model.ProductName;
            ViewBag.Price = model.Price;
            ViewBag.Quantity = model.Quantity;
            ViewBag.Description = model.Description;
            ViewBag.Category = model.Category;
            ViewBag.TaxRate = model.TaxRate;
            ViewBag.Message = "Dodano produkt";
            return View(model);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
