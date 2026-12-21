using Microsoft.AspNetCore.Mvc;
using MVC_SKLEP.Models;

namespace MVC_SKLEP.Controllers
{
    public class ProductController : Controller
    {
        private readonly MyDbContext db;

        public ProductController(MyDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(ProductViewModel model)
        {
            if(ModelState.IsValid)
            {
                db.Products.Add(model);
                db.SaveChanges();
            }
          
            ViewBag.ProductName = model.ProductName;
            ViewBag.Message = "Dodano produkt: " + model.ProductName;
            return View(model);
        }

        [HttpGet]
        public IActionResult GetProduct(int? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var product = db.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult GetAllProducts() 
        {

            var produkty = db.Products.ToList();
            return View("ProductList", produkty);

        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
