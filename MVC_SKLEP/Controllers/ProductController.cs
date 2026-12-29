using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp.Formats;
using MVC_SKLEP.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MVC_SKLEP.Controllers
{
    public class ProductController : Controller
    {
        private readonly MyDbContext db;

        private readonly IWebHostEnvironment env;

        public ProductController(MyDbContext db, IWebHostEnvironment env)
        {
            this.db = db;
            this.env = env;
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(
            [Bind("ProductName,Price,Quantity,Description,Category,TaxRate")] ProductViewModel model,
            List<IFormFile> images, int? mainIndex)
        {
            if (images.Count < 2)
                ModelState.AddModelError("", "Wybierz co najmniej dwa zdjęcia.");
            else if (mainIndex == null || mainIndex < 0 || mainIndex >= images.Count)
                ModelState.AddModelError("", "Wskaż zdjęcie główne.");

            if (images.Any(file => file.Length is 0 or > 5 * 1024 * 1024))
                ModelState.AddModelError("", "Każdy plik musi być niepusty i mieć maksymalnie 5 MB.");

            if (!ModelState.IsValid)
                return View(model);

            var paths = new List<string>();
            var saved = false;
            try
            {
                for (int i = 0; i < images.Count; i++)
                {
                    var image = await SaveImageAsync(images[i], paths);
                    image.IsMain = i == mainIndex;
                    model.Images.Add(image);
                }

                db.Products.Add(model);
                await db.SaveChangesAsync();
                saved = true;
                return RedirectToAction(nameof(GetProduct), new { id = model.Id });
            }
            catch (Exception ex) when (ex is UnknownImageFormatException or InvalidImageContentException
                                       or InvalidDataException or NotSupportedException)
            {
                ModelState.AddModelError("", "Wybierz poprawne zdjęcia JPG lub PNG do 20 megapikseli.");
                return View(model);
            }
            finally
            {
                if (!saved)
                {
                    foreach (var path in paths)
                        System.IO.File.Delete(path);
                }
            }
        }

        private async Task<ProductImage> SaveImageAsync(IFormFile file, List<string> paths)
        {
            using var stream = file.OpenReadStream();
            var options = new DecoderOptions { MaxFrames = 1 };
            var info = await Image.IdentifyAsync(options, stream);
            if (info.Metadata.DecodedImageFormat?.Name is not ("JPEG" or "PNG")
                || (long)info.Width * info.Height > 20_000_000)
                throw new InvalidDataException();

            stream.Position = 0;
            using var photo = await Image.LoadAsync(options, stream);
            photo.Mutate(x => x.AutoOrient());

            var name = Guid.NewGuid().ToString("N") + ".png";
            var root = Path.Combine(env.WebRootPath, "images", "products");
            var original = Directory.CreateDirectory(Path.Combine(root, "original"));
            var thumbnails = Directory.CreateDirectory(Path.Combine(root, "thumbnails"));
            var fullPath = Path.Combine(original.FullName, name);
            var thumbnailPath = Path.Combine(thumbnails.FullName, name);

            paths.Add(fullPath);
            await photo.SaveAsPngAsync(fullPath);

            photo.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(300, 300),
                Mode = ResizeMode.Max
            }));
            paths.Add(thumbnailPath);
            await photo.SaveAsPngAsync(thumbnailPath);

            return new ProductImage
            {
                ImagePath = "/images/products/original/" + name,
                ThumbnailPath = "/images/products/thumbnails/" + name
            };
        }

        [HttpGet]
        public IActionResult GetProduct(long? id)
        {
            if(id == null)
            {
                return NotFound();
            }
            var product = db.Products.AsNoTracking().Include(p => p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.Id))
                .SingleOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View("GetProduct", product);
        }

        [HttpGet]
        public IActionResult GetAllProducts() 
        {

            var produkty = db.Products.AsNoTracking().Include(p => p.Images.Where(i => i.IsMain)).ToList();
            return View("ProductList", produkty);

        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
