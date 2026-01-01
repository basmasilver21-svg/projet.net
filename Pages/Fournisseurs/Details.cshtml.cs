using GestionProduits.Data;
using GestionProduits.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Fournisseurs
{
    [Authorize(Roles = "Admin,User")]
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Fournisseur Fournisseur { get; set; }
        public List<Product> Produits { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Fournisseur = await _context.Fournisseurs
                .FirstOrDefaultAsync(m => m.FournisseurId == id);

            if (Fournisseur == null)
            {
                return NotFound();
            }

            // Récupérer les produits de ce fournisseur
            Produits = await _context.Products
                .Where(p => p.FournisseurId == id)
                .OrderBy(p => p.Nom)
                .ToListAsync();

            return Page();
        }
    }
}