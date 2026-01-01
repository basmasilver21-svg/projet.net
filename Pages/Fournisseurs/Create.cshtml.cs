using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionProduits.Data;
using GestionProduits.Models;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Fournisseurs
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Fournisseur Fournisseur { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Fournisseurs.Add(Fournisseur);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Fournisseur '{Fournisseur.Nom}' ajouté avec succès!";
            return RedirectToPage("./Index");
        }
    }
}