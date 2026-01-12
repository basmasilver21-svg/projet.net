using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using GestionProduits.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace GestionProduits.Controllers
{
    [Authorize]
    public class PanierController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPanierService _panierService;
        private readonly UserManager<IdentityUser> _userManager;

        public PanierController(ApplicationDbContext context, IPanierService panierService, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _panierService = panierService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var panier = _panierService.GetPanier();
            
            // Récupérer les informations complètes des produits
            var panierAvecProduits = new List<(PanierItem Item, Product? Product)>();
            
            foreach (var item in panier.Items)
            {
                var product = await _context.Products
                    .Include(p => p.Fournisseur)
                    .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
                
                panierAvecProduits.Add((item, product));
            }
            
            return View(panierAvecProduits);
        }

        [HttpPost]
        public async Task<IActionResult> AjouterAuPanier(int productId, int quantite = 1)
        {
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            if (quantite > product.Quantite)
            {
                TempData["Error"] = "Quantité demandée non disponible en stock.";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var panierItem = new PanierItem
            {
                ProductId = product.ProductId,
                Nom = product.Nom,
                Prix = product.Prix,
                Quantite = quantite,
                ImageUrl = product.ImageUrl
            };

            _panierService.AjouterAuPanier(panierItem);
            
            TempData["Success"] = $"{product.Nom} ajouté au panier.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ModifierQuantite(int productId, int quantite)
        {
            if (quantite <= 0)
            {
                _panierService.RetirerDuPanier(productId);
            }
            else
            {
                _panierService.MettreAJourQuantite(productId, quantite);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> SupprimerDuPanier(int productId)
        {
            _panierService.RetirerDuPanier(productId);
            
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ViderPanier()
        {
            _panierService.ViderPanier();
            
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Checkout()
        {
            var panier = _panierService.GetPanier();

            if (!panier.Items.Any())
            {
                TempData["Error"] = "Votre panier est vide.";
                return RedirectToAction("Index");
            }

            var user = await _userManager.GetUserAsync(User);
            var commande = new Commande
            {
                UserId = _userManager.GetUserId(User),
                Email = user?.Email ?? "",
                Total = panier.TotalPrix
            };

            return View(commande);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Commande commande)
        {
            var userId = _userManager.GetUserId(User);
            commande.UserId = userId;

            if (ModelState.IsValid)
            {
                var panier = _panierService.GetPanier();

                if (!panier.Items.Any())
                {
                    TempData["Error"] = "Votre panier est vide.";
                    return RedirectToAction("Index");
                }

                // Créer les items de commande
                foreach (var item in panier.Items)
                {
                    commande.Items.Add(new CommandeItem
                    {
                        ProductId = item.ProductId,
                        Quantite = item.Quantite,
                        Prix = item.Prix,
                        Nom = item.Nom
                    });
                }

                commande.CalculerTotal();
                commande.Statut = StatutCommande.Confirmee;

                _context.Commandes.Add(commande);
                await _context.SaveChangesAsync();

                // Vider le panier
                _panierService.ViderPanier();

                return RedirectToAction("CommandeConfirmee", new { id = commande.CommandeId });
            }

            return View(commande);
        }

        public async Task<IActionResult> CommandeConfirmee(int id)
        {
            var commande = await _context.Commandes
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.CommandeId == id);

            if (commande == null)
            {
                return NotFound();
            }

            return View(commande);
        }
    }
}