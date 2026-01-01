using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using GestionProduits.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Products
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IImageService _imageService;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(ApplicationDbContext context, IImageService imageService, IWebHostEnvironment environment)
        {
            _context = context;
            _imageService = imageService;
            _environment = environment;
        }

        [BindProperty]
        public Product Product { get; set; }

        public SelectList Fournisseurs { get; set; }

        public async Task OnGetAsync()
        {
            await LoadFournisseurs();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadFournisseurs();
                return Page();
            }

            // Gestion de l'image
            if (Product.ImageFile != null && Product.ImageFile.Length > 0)
            {
                // Définir le chemin de sauvegarde
                string uploadPath = "uploads/products";

                // Sauvegarder et redimensionner l'image
                Product.ImageFileName = await _imageService.SaveImageAsync(
                    Product.ImageFile,
                    uploadPath,
                    maxWidth: 800,
                    maxHeight: 600
                );
            }

            // Définir la date d'ajout
            Product.DateAjout = DateTime.Now;

            _context.Products.Add(Product);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Produit ajouté avec succès!";
            return RedirectToPage("./Index");
        }

        private async Task LoadFournisseurs()
        {
            var fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();

            Fournisseurs = new SelectList(fournisseurs, "FournisseurId", "Nom");
        }
    }
}