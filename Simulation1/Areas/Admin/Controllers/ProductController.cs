using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation1.Areas.Admin.ViewModels.Product;
using Simulation1.DAL;
using Simulation1.Models;
using Simulation1.Utilities;

namespace Simulation1.Areas.Admin.Controllers
{
    //[Authorize(Roles = "Admin")]

    [Area("Admin")]
    public class ProductController : Controller
    {

        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products
                .Include(p => p.Category)
                .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            if (productVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (!productVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (productVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File size can not exceed 2MB");
                return View();
            }
            if (!ModelState.IsValid) return View();
            Product product = new Product()
            {
                Name = productVM.Name,
                Description = productVM.Description,
                Price = productVM.Price,
                GameId = productVM.GameId,
                CategoryId = productVM.CategoryId
            };
            product.ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products");

            await _db.Products.AddAsync(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = true;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            Product product = await _db.Products.FindAsync(id);
            product.IsDeleted = false;
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Update(int? id)
        {
            ViewBag.Categories = await _db.Categories.ToListAsync();
            Product product = await _db.Products.FindAsync(id);

            UpdateProductVM productVM = new UpdateProductVM()
            {
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                CategoryId = product.CategoryId
            };
            return View(productVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVM productVM)
        {
            if (productVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Image is required");
                return View();
            }
            if (!productVM.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (productVM.ImageFile.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError("ImageFile", "File size can not exceed 2MB");
                return View();
            }

            if (!ModelState.IsValid) return View();
            ViewBag.Categories = await _db.Categories.ToListAsync();
            Product oldProduct = await _db.Products.FindAsync(productVM.Id);

            oldProduct.Name = productVM.Name;
            oldProduct.Description = productVM.Description;
            oldProduct.Price = productVM.Price;
            oldProduct.ImageUrl = productVM.ImageFile.SaveImage(_env, "uploads/products");
            oldProduct.CategoryId = productVM.CategoryId;

            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
