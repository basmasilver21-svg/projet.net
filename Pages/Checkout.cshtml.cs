using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using GestionProduits.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages
{
    [Authorize(Roles = "Admin,User")]
    public class CheckoutModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IPanierService _panierService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<CheckoutModel> _logger;

        public CheckoutModel(
            ApplicationDbContext context,
            IPanierService panierService,
            UserManager<IdentityUser> userManager,
            ILogger<CheckoutModel> logger)
        {
            _context = context;
            _panierService = panierService;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public Commande Commande { get; set; } = new Commande();

        public Panier Panier { get; set; } = new Panier();

        public decimal TotalCommande { get; set; }

        public IActionResult OnGet()
        {
            Console.WriteLine("=== CHECKOUT OnGet() ===");
            Panier = _panierService.GetPanier();
            Console.WriteLine($"Panier items: {Panier?.Items?.Count ?? 0}");

            if (Panier == null || Panier.Items.Count == 0)
            {
                Console.WriteLine("REDIRECTION: Panier vide");
                TempData["ErrorMessage"] = "Votre panier est vide";
                return RedirectToPage("/Panier");
            }

            TotalCommande = Panier.TotalPrix;
            Console.WriteLine($"Panier total: {TotalCommande:C}");

            // Pre-remplir les informations si l'utilisateur est connecte
            if (User.Identity.IsAuthenticated)
            {
                var user = _userManager.GetUserAsync(User).Result;
                Commande = new Commande
                {
                    NomComplet = User.Identity.Name,
                    Email = user?.Email ?? User.Identity.Name
                };
                Console.WriteLine($"Utilisateur pré-rempli: {Commande.NomComplet}, {Commande.Email}");
            }
            else
            {
                Commande = new Commande();
                Console.WriteLine("Utilisateur non connecté");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("\n=== DEBUT CHECKOUT OnPostAsync ===");
            Console.WriteLine($"User: {User.Identity?.Name}");
            Console.WriteLine($"User authentifie: {User.Identity?.IsAuthenticated}");

            // Log des données du formulaire
            Console.WriteLine($"Donnees formulaire:");
            Console.WriteLine($"  NomComplet: {Commande?.NomComplet}");
            Console.WriteLine($"  Email: {Commande?.Email}");
            Console.WriteLine($"  Telephone: {Commande?.Telephone}");
            Console.WriteLine($"  Adresse: {Commande?.Adresse}");
            Console.WriteLine($"  Ville: {Commande?.Ville}");
            Console.WriteLine($"  CodePostal: {Commande?.CodePostal}");

            Panier = _panierService.GetPanier();
            Console.WriteLine($"Panier items: {Panier?.Items?.Count ?? 0}");

            if (Panier == null || Panier.Items.Count == 0)
            {
                Console.WriteLine("ERREUR: Panier vide");
                ModelState.AddModelError(string.Empty, "Votre panier est vide");
                return Page();
            }

            Console.WriteLine($"Panier total: {Panier.TotalPrix:C}");

            // Récupérer l'utilisateur actuel
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                Console.WriteLine("ERREUR: Utilisateur non trouve");
                ModelState.AddModelError(string.Empty, "Vous devez être connecté pour passer une commande.");
                return Page();
            }

            Console.WriteLine($"Utilisateur trouvé: {user.Email}, ID: {user.Id}");

            // CRITIQUE: Remplir les propriétés qui ne sont pas dans le formulaire
            Commande.UserId = user.Id;
            Commande.User = user;
            Commande.DateCommande = DateTime.Now;
            Commande.Statut = StatutCommande.EnAttente;
            Commande.Total = Panier.TotalPrix;

            // Générer le numéro de commande
            Commande.GenererNumeroCommande();

            // Initialiser la collection Items
            Commande.Items = new System.Collections.Generic.List<CommandeItem>();

            // CRITIQUE: Nettoyer ModelState pour les champs qui ne sont pas dans le formulaire
            ModelState.Remove("Commande.UserId");
            ModelState.Remove("Commande.User");
            ModelState.Remove("Commande.DateCommande");
            ModelState.Remove("Commande.Statut");
            ModelState.Remove("Commande.NumeroCommande");
            ModelState.Remove("Commande.Total");
            ModelState.Remove("Commande.Items");
            ModelState.Remove("Commande.CommandeId");
            ModelState.Remove("Commande.StatutTexte");
            ModelState.Remove("Commande.TotalTTC");
            ModelState.Remove("Commande.Taxe");

            // Vérifier ModelState APRÈS le nettoyage
            Console.WriteLine($"\nModelState.IsValid après nettoyage: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("\n=== MODELSTATE INVALIDE ===");
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    if (errors.Any())
                    {
                        Console.WriteLine($"  {key}: {string.Join(", ", errors.Select(e => e.ErrorMessage))}");
                    }
                }
                TotalCommande = Panier.TotalPrix;
                return Page();
            }

            Console.WriteLine("\n=== MODELSTATE VALIDE ===");
            Console.WriteLine($"Numéro de commande généré: {Commande.NumeroCommande}");
            Console.WriteLine($"Total commande: {Commande.Total:C}");
            Console.WriteLine($"Statut: {Commande.Statut}");
            Console.WriteLine($"Client: {Commande.NomComplet}");

            try
            {
                // Vérifier le stock
                var productIds = Panier.Items.Select(i => i.ProductId).ToList();
                Console.WriteLine($"Product IDs dans le panier: {string.Join(", ", productIds)}");

                var produitsEnStock = await _context.Products
                    .Where(p => productIds.Contains(p.ProductId))
                    .ToDictionaryAsync(p => p.ProductId);

                Console.WriteLine($"Produits trouvés en stock: {produitsEnStock.Count}");

                // Vérifier chaque produit
                foreach (var item in Panier.Items)
                {
                    if (!produitsEnStock.TryGetValue(item.ProductId, out var product))
                    {
                        Console.WriteLine($"ERREUR: Produit {item.ProductId} non trouvé");
                        ModelState.AddModelError(string.Empty, $"Le produit {item.Nom} n'existe plus");
                        return Page();
                    }

                    if (product.Quantite < item.Quantite)
                    {
                        Console.WriteLine($"ERREUR: Stock insuffisant pour {item.Nom}");
                        ModelState.AddModelError(string.Empty,
                            $"Stock insuffisant pour {item.Nom}. Disponible: {product.Quantite}, Demande: {item.Quantite}");
                        return Page();
                    }

                    Console.WriteLine($"Stock OK pour {item.Nom}: {product.Quantite} disponible");
                }

                // CRITIQUE: Créer une NOUVELLE instance de commande pour éviter les problèmes de suivi EF
                var nouvelleCommande = new Commande
                {
                    UserId = user.Id,
                    User = user,
                    DateCommande = DateTime.Now,
                    Statut = StatutCommande.EnAttente,
                    Total = Panier.TotalPrix,
                    NomComplet = Commande.NomComplet,
                    Email = Commande.Email,
                    Telephone = Commande.Telephone,
                    Adresse = Commande.Adresse,
                    Ville = Commande.Ville,
                    CodePostal = Commande.CodePostal,
                    Notes = Commande.Notes
                };

                // Générer le numéro de commande pour la nouvelle instance
                nouvelleCommande.GenererNumeroCommande();

                Console.WriteLine($"\nCréation de la commande:");
                Console.WriteLine($"  - Numéro: {nouvelleCommande.NumeroCommande}");
                Console.WriteLine($"  - Total: {nouvelleCommande.Total:C}");
                Console.WriteLine($"  - Client: {nouvelleCommande.NomComplet}");

                // Sauvegarder la commande (sans les items d'abord pour obtenir l'ID)
                _context.Commandes.Add(nouvelleCommande);
                await _context.SaveChangesAsync(); // Première sauvegarde pour obtenir CommandeId

                Console.WriteLine($"Commande créée avec ID: {nouvelleCommande.CommandeId}");

                // Ajouter les items de commande
                Console.WriteLine("\nCréation des items de commande:");
                foreach (var item in Panier.Items)
                {
                    var commandeItem = new CommandeItem
                    {
                        CommandeId = nouvelleCommande.CommandeId,
                        ProductId = item.ProductId,
                        Nom = item.Nom,
                        Prix = item.Prix,
                        Quantite = item.Quantite
                    };

                    Console.WriteLine($"  - {item.Nom} x{item.Quantite} à {item.Prix:C}");

                    // Mettre à jour le stock
                    var product = produitsEnStock[item.ProductId];
                    var ancienStock = product.Quantite;
                    product.Quantite -= item.Quantite;
                    Console.WriteLine($"    Stock mis à jour: {product.Nom} ({ancienStock} → {product.Quantite})");

                    _context.CommandeItems.Add(commandeItem);
                }

                // Sauvegarder les items et le stock mis à jour
                var result = await _context.SaveChangesAsync();
                Console.WriteLine($"SaveChangesAsync résultat: {result} enregistrements");

                // Vider le panier
                _panierService.ViderPanier();
                Console.WriteLine("Panier vidé");

                _logger.LogInformation($"Commande #{nouvelleCommande.NumeroCommande} créée par {user.Email}");

                TempData["SuccessMessage"] = $"Commande #{nouvelleCommande.NumeroCommande} créée avec succès!";
                Console.WriteLine($"\n=== SUCCÈS ===");
                Console.WriteLine($"Redirection vers CommandeConfirmee avec ID: {nouvelleCommande.CommandeId}");
                return RedirectToPage("/CommandeConfirmee", new { id = nouvelleCommande.CommandeId });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"\n=== ERREUR BD UPDATE ===");
                Console.WriteLine($"Message: {dbEx.Message}");
                if (dbEx.InnerException != null)
                {
                    Console.WriteLine($"Inner: {dbEx.InnerException.Message}");
                    Console.WriteLine($"Inner StackTrace: {dbEx.InnerException.StackTrace}");
                }
                ModelState.AddModelError(string.Empty, $"Erreur base de données: {dbEx.InnerException?.Message ?? dbEx.Message}");
                TotalCommande = Panier.TotalPrix;
                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n=== ERREUR GENERALE ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                ModelState.AddModelError(string.Empty, $"Erreur: {ex.Message}");
                TotalCommande = Panier.TotalPrix;
                return Page();
            }
        }
    }
}