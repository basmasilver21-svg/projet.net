using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using GestionProduits.Services;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Products
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;

        public EditModel(ApplicationDbContext context, IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        [BindProperty]
        public Product Product { get; set; }

        [BindProperty]
        public bool DeleteImage { get; set; }

        public SelectList Fournisseurs { get; set; }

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

            await LoadFournisseurs();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadFournisseurs();
                return Page();
            }

            // Récupérer le produit existant pour conserver certaines données
            var existingProduct = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == Product.ProductId);

            if (existingProduct == null)
            {
                return NotFound();
            }

            // Gestion de l'image
            string uploadPath = "uploads/products";

            // Si on demande la suppression de l'image
            if (DeleteImage && !string.IsNullOrEmpty(existingProduct.ImageFileName))
            {
                _imageService.DeleteImage(existingProduct.ImageFileName, uploadPath);
                Product.ImageFileName = null;
            }
            else if (Product.ImageFile != null && Product.ImageFile.Length > 0)
            {
                // Supprimer l'ancienne image si elle existe
                if (!string.IsNullOrEmpty(existingProduct.ImageFileName))
                {
                    _imageService.DeleteImage(existingProduct.ImageFileName, uploadPath);
                }

                // Sauvegarder la nouvelle image
                Product.ImageFileName = await _imageService.SaveImageAsync(
                    Product.ImageFile,
                    uploadPath,
                    maxWidth: 800,
                    maxHeight: 600
                );
            }
            else
            {
                // Conserver l'image existante
                Product.ImageFileName = existingProduct.ImageFileName;
            }

            // Conserver la date d'ajout originale
            Product.DateAjout = existingProduct.DateAjout;

            _context.Attach(Product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(Product.ProductId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            TempData["SuccessMessage"] = "Produit modifié avec succès!";
            return RedirectToPage("./Index");
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }

        private async Task LoadFournisseurs()
        {
            var fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();

            Fournisseurs = new SelectList(fournisseurs, "FournisseurId", "Nom", Product?.FournisseurId);
        }
    }
}