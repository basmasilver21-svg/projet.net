using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using GestionProduits.Services;
using Microsoft.AspNetCore.Authorization;

namespace GestionProduits.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;

        public ProductsController(ApplicationDbContext context, IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        // GET: Products
        public async Task<IActionResult> Index(string searchString, string category, int? page)
        {
            var products = _context.Products.Include(p => p.Fournisseur).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Nom.Contains(searchString) || 
                                             p.Description.Contains(searchString));
            }

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Categorie == category);
            }

            ViewBag.SearchString = searchString;
            ViewBag.Category = category;
            ViewBag.Categories = await _context.Products
                .Select(p => p.Categorie)
                .Distinct()
                .ToListAsync();

            const int pageSize = 12;
            int pageNumber = page ?? 1;
            
            var totalItems = await products.CountAsync();
            var items = await products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(items);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Fournisseur)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _context.Products
                .Select(p => p.Categorie)
                .Distinct()
                .ToListAsync();
            
            ViewBag.Fournisseurs = await _context.Fournisseurs.ToListAsync();
            
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("ProductId,Nom,Description,Prix,Quantite,Categorie,FournisseurId,ImageFile")] Product product)
        {
            if (ModelState.IsValid)
            {
                // Gestion de l'image
                if (product.ImageFile != null)
                {
                    product.ImageFileName = await _imageService.SaveImageAsync(product.ImageFile, "products");
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _context.Products
                .Select(p => p.Categorie)
                .Distinct()
                .ToListAsync();
            
            ViewBag.Fournisseurs = await _context.Fournisseurs.ToListAsync();
            
            return View(product);
        }

        // GET: Products/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = await _context.Products
                .Select(p => p.Categorie)
                .Distinct()
                .ToListAsync();
            
            ViewBag.Fournisseurs = await _context.Fournisseurs.ToListAsync();

            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Nom,Description,Prix,Quantite,Categorie,FournisseurId,ImageFileName,ImageFile,DateAjout")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Gestion de l'image
                    if (product.ImageFile != null)
                    {
                        // Supprimer l'ancienne image si elle existe
                        if (!string.IsNullOrEmpty(product.ImageFileName))
                        {
                            _imageService.DeleteImage(product.ImageFileName, "products");
                        }
                        
                        product.ImageFileName = await _imageService.SaveImageAsync(product.ImageFile, "products");
                    }

                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = await _context.Products
                .Select(p => p.Categorie)
                .Distinct()
                .ToListAsync();
            
            ViewBag.Fournisseurs = await _context.Fournisseurs.ToListAsync();

            return View(product);
        }

        // GET: Products/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Fournisseur)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Supprimer l'image associée
                if (!string.IsNullOrEmpty(product.ImageFileName))
                {
                    _imageService.DeleteImage(product.ImageFileName, "products");
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}