using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Fournisseurs
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Fournisseur Fournisseur { get; set; }
        public int ProduitsCount { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Fournisseur = await _context.Fournisseurs
                .Include(f => f.Products)
                .FirstOrDefaultAsync(m => m.FournisseurId == id);

            if (Fournisseur == null)
            {
                return NotFound();
            }

            ProduitsCount = Fournisseur.Products?.Count ?? 0;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Fournisseur = await _context.Fournisseurs.FindAsync(id);

            if (Fournisseur != null)
            {
                // D'abord, mettre à null le FournisseurId dans tous les produits associés
                var produitsAssocies = await _context.Products
                    .Where(p => p.FournisseurId == id)
                    .ToListAsync();

                foreach (var produit in produitsAssocies)
                {
                    produit.FournisseurId = null;
                }

                // Ensuite supprimer le fournisseur
                _context.Fournisseurs.Remove(Fournisseur);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Fournisseur '{Fournisseur.Nom}' supprimé avec succès!";
            }

            return RedirectToPage("./Index");
        }
    }
}