using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Fournisseurs
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Fournisseur> Fournisseurs { get; set; }

        public async Task OnGetAsync()
        {
            Fournisseurs = await _context.Fournisseurs
                .Include(f => f.Products)
                .OrderBy(f => f.Nom)
                .ToListAsync();

            // Calculer le nombre de produits pour chaque fournisseur
            foreach (var fournisseur in Fournisseurs)
            {
                fournisseur.NombreProduits = fournisseur.Products?.Count ?? 0;
            }
        }
    }
}