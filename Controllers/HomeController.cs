using Microsoft.AspNetCore.Mvc;
using GestionProduits.Models;
using GestionProduits.Data;
using Microsoft.EntityFrameworkCore;

namespace GestionProduits.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var products = await _context.Products
                    .Include(p => p.Fournisseur)
                    .Take(8)
                    .ToListAsync();
                
                return View(products);
            }
            catch (Exception)
            {
                // En cas d'erreur, retourner une liste vide
                return View(new List<Product>());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}