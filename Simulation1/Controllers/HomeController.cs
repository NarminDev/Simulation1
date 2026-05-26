using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation1.DAL;
using Simulation1.Models;
using System.Diagnostics;

namespace Simulation1.Controllers
{
    public class HomeController : Controller
    {
    
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            List<Product> products =await _db.Products
            .Include(p => p.Category)
            .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null)
            {
                return View();
            }
            Product? product = await _db.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
            return View(product);
        }


    }
}
