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
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly ILogger<DeleteModel> _logger;

        public DeleteModel(
            ApplicationDbContext context,
            IImageService imageService,
            ILogger<DeleteModel> logger)
        {
            _context = context;
            _imageService = imageService;
            _logger = logger;
        }

        [BindProperty]
        public Product Product { get; set; }

        public string ImagePath { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Charger le produit avec son fournisseur
            Product = await _context.Products
                .Include(p => p.Fournisseur)
                .AsNoTracking()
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

            try
            {
                // Récupérer le produit avec suivi des changements
                Product = await _context.Products.FindAsync(id);

                if (Product != null)
                {
                    // Journaliser la suppression
                    _logger.LogInformation("Suppression du produit {ProductId}: {ProductName}",
                        Product.ProductId, Product.Nom);

                    // Supprimer l'image associée si elle existe
                    if (!string.IsNullOrEmpty(Product.ImageFileName))
                    {
                        _logger.LogInformation("Suppression de l'image associée: {ImageFileName}",
                            Product.ImageFileName);

                        _imageService.DeleteImage(Product.ImageFileName, "uploads/products");
                    }

                    // Supprimer le produit de la base de données
                    _context.Products.Remove(Product);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation("Produit {ProductId} supprimé avec succès", Product.ProductId);

                    // Message de succès
                    TempData["SuccessMessage"] = $"Le produit '{Product.Nom}' a été supprimé avec succès.";

                    // Ajouter un message d'information pour l'historique
                    TempData["InfoMessage"] = $"ID du produit supprimé: {Product.ProductId}";
                }
                else
                {
                    _logger.LogWarning("Tentative de suppression d'un produit inexistant: {ProductId}", id);
                    TempData["ErrorMessage"] = "Le produit que vous essayez de supprimer n'existe pas.";
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression du produit {ProductId}", id);

                // Gestion des erreurs de clé étrangère
                if (ex.InnerException != null && ex.InnerException.Message.Contains("REFERENCE constraint"))
                {
                    TempData["ErrorMessage"] = "Impossible de supprimer ce produit car il est référencé dans d'autres données.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Une erreur est survenue lors de la suppression. Veuillez réessayer.";
                }

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue lors de la suppression du produit {ProductId}", id);
                TempData["ErrorMessage"] = "Une erreur inattendue est survenue. Veuillez contacter l'administrateur.";

                return RedirectToPage("./Index");
            }

            return RedirectToPage("./Index");
        }
    }
}