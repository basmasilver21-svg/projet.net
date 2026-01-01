using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionProduits.Services;
using GestionProduits.Models;
using System.Linq;

namespace GestionProduits.Pages
{
    [Authorize(Roles = "Admin,User")]
    public class PanierModel : PageModel
    {
        private readonly IPanierService _panierService;

        public PanierModel(IPanierService panierService)
        {
            _panierService = panierService;
        }

        public Panier Panier { get; set; } = new Panier(); // Initialisez avec une nouvelle instance

        public void OnGet()
        {
            Panier = _panierService.GetPanier();

            // Assurez-vous que Panier n'est jamais null
            if (Panier == null)
            {
                Panier = new Panier();
            }
        }

        // AJOUT: Handler pour le compteur AJAX
        public IActionResult OnGetCartCount()
        {
            var panier = _panierService.GetPanier();
            var count = panier?.Items?.Sum(i => i.Quantite) ?? 0;
            return new JsonResult(new { count = count });
        }

        public IActionResult OnPostMettreAJour(int productId, int quantite)
        {
            if (quantite < 1)
            {
                TempData["ErrorMessage"] = "La quantite doit etre au moins 1";
                return RedirectToPage();
            }

            _panierService.MettreAJourQuantite(productId, quantite);
            TempData["SuccessMessage"] = "Quantite mise a jour";
            return RedirectToPage();
        }

        public IActionResult OnPostRetirer(int productId)
        {
            _panierService.RetirerDuPanier(productId);
            TempData["SuccessMessage"] = "Produit retie du panier";
            return RedirectToPage();
        }

        public IActionResult OnPostVider()
        {
            _panierService.ViderPanier();
            TempData["SuccessMessage"] = "Panier vid?";
            return RedirectToPage();
        }
    }
}