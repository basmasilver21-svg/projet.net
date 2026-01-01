using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using GestionProduits.Services;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Products
{
    [Authorize(Roles = "Admin,User")]
    public class AjouterAuPanierModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IPanierService _panierService;

        public AjouterAuPanierModel(ApplicationDbContext context, IPanierService panierService)
        {
            _context = context;
            _panierService = panierService;
        }

        [BindProperty]
        public int Quantite { get; set; } = 1;

        public Product Product { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Product = await _context.Products
                .Include(p => p.Fournisseur)
                .FirstOrDefaultAsync(m => m.ProductId == id);

            if (Product == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Product = await _context.Products.FindAsync(id);

            if (Product == null)
            {
                return NotFound();
            }

            if (Quantite < 1)
            {
                ModelState.AddModelError("Quantite", "La quantité doit être au moins 1");
                return Page();
            }

            if (Quantite > Product.Quantite)
            {
                ModelState.AddModelError("Quantite", $"Stock insuffisant. Quantité disponible: {Product.Quantite}");
                return Page();
            }

            var panierItem = new PanierItem
            {
                ProductId = Product.ProductId,
                Nom = Product.Nom,
                Prix = Product.Prix,
                Quantite = Quantite,
                ImageUrl = Product.ImageUrl
            };

            _panierService.AjouterAuPanier(panierItem);

            TempData["SuccessMessage"] = $"{Product.Nom} a été ajouté au panier!";
            return RedirectToPage("./Index");
        }
    }
}