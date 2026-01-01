using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using System;
using System.Threading.Tasks;

namespace GestionProduits.Pages
{
    public class CommandeConfirmeeModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CommandeConfirmeeModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Commande Commande { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            Console.WriteLine("\n=== COMMANDECONFIRMEE OnGetAsync ===");
            Console.WriteLine($"ID reçu: {id}");

            if (id == null)
            {
                Console.WriteLine("ERREUR: ID null");
                return NotFound();
            }

            try
            {
                // Test 1: Récupérer juste la commande sans les items
                Console.WriteLine("Test 1: Récupération commande seule");
                var commandeSimple = await _context.Commandes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CommandeId == id);

                if (commandeSimple == null)
                {
                    Console.WriteLine("ERREUR: Commande non trouvée");
                    return NotFound();
                }

                Console.WriteLine($"Commande trouvée: {commandeSimple.NumeroCommande}");
                Console.WriteLine($"Statut: {commandeSimple.Statut}");
                Console.WriteLine($"Total: {commandeSimple.Total:C}");

                // Test 2: Récupérer avec Include MAIS en utilisant Select pour voir les champs
                Console.WriteLine("\nTest 2: Récupération des items séparément");

                // D'abord charger les items
                var items = await _context.CommandeItems
                    .AsNoTracking()
                    .Where(i => i.CommandeId == id)
                    .ToListAsync();

                Console.WriteLine($"Items trouvés: {items.Count}");

                foreach (var item in items)
                {
                    Console.WriteLine($"  - Item: {item.Nom}, Qty: {item.Quantite}, Prix: {item.Prix:C}");
                    Console.WriteLine($"    CommandeId: {item.CommandeId}, Type: {item.CommandeId.GetType()}");
                    Console.WriteLine($"    ProductId: {item.ProductId}, Type: {item.ProductId.GetType()}");
                    Console.WriteLine($"    CommandeItemId: {item.CommandeItemId}, Type: {item.CommandeItemId.GetType()}");

                    // Vérifier le produit
                    var product = await _context.Products
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);

                    if (product != null)
                    {
                        Console.WriteLine($"    Produit trouvé: {product.Nom}, Stock: {product.Quantite}");
                    }
                }

                // Maintenant charger la commande complète avec Include
                Console.WriteLine("\nTest 3: Récupération avec Include");
                Commande = await _context.Commandes
                    .AsNoTracking()
                    .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.CommandeId == id);

                Console.WriteLine($"Commande chargée: {Commande?.NumeroCommande ?? "NULL"}");
                Console.WriteLine($"Items chargés: {Commande?.Items?.Count ?? 0}");

                if (Commande == null)
                {
                    Console.WriteLine("ERREUR: Commande non trouvée après Include");
                    return NotFound();
                }

                Console.WriteLine($"\n=== SUCCÈS: Commande chargée ===");
                Console.WriteLine($"Numéro: {Commande.NumeroCommande}");
                Console.WriteLine($"Client: {Commande.NomComplet}");
                Console.WriteLine($"Total: {Commande.Total:C}");
                Console.WriteLine($"Nombre d'items: {Commande.Items.Count}");

                foreach (var item in Commande.Items)
                {
                    Console.WriteLine($"  - {item.Nom} x{item.Quantite} à {item.Prix:C}");
                }

                return Page();
            }
            catch (InvalidCastException castEx)
            {
                Console.WriteLine($"\n=== ERREUR DE CAST ===");
                Console.WriteLine($"Message: {castEx.Message}");
                Console.WriteLine($"StackTrace: {castEx.StackTrace}");

                // Solution alternative: Charger manuellement
                Console.WriteLine("\nEssai de solution alternative...");
                return await LoadDataManually(id.Value);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n=== ERREUR GENERALE ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                // Afficher les détails de l'erreur
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    Console.WriteLine($"Inner StackTrace: {ex.InnerException.StackTrace}");
                }

                // Essayer de charger manuellement
                Console.WriteLine("\nEssai de chargement manuel...");
                return await LoadDataManually(id.Value);
            }
        }

        private async Task<IActionResult> LoadDataManually(int id)
        {
            try
            {
                Console.WriteLine("\n=== CHARGEMENT MANUEL ===");

                // Charger la commande
                Commande = await _context.Commandes
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.CommandeId == id);

                if (Commande == null)
                {
                    Console.WriteLine("ERREUR: Commande non trouvée en manuel");
                    return NotFound();
                }

                Console.WriteLine($"Commande chargée: {Commande.NumeroCommande}");

                // Initialiser la collection Items
                Commande.Items = new System.Collections.Generic.List<CommandeItem>();

                // Charger les items séparément avec vérification de type
                var items = await _context.CommandeItems
                    .AsNoTracking()
                    .Where(i => i.CommandeId == id)
                    .ToListAsync();

                Console.WriteLine($"Items à charger: {items.Count}");

                foreach (var item in items)
                {
                    Console.WriteLine($"Chargement item: {item.Nom}");

                    // Vérifier les types
                    Console.WriteLine($"  Types - CommandeId: {item.CommandeId} ({item.CommandeId.GetType()})");
                    Console.WriteLine($"         ProductId: {item.ProductId} ({item.ProductId.GetType()})");

                    // Forcer la conversion si nécessaire
                    var safeItem = new CommandeItem
                    {
                        CommandeItemId = item.CommandeItemId,
                        CommandeId = Convert.ToInt32(item.CommandeId),
                        ProductId = Convert.ToInt32(item.ProductId),
                        Nom = item.Nom,
                        Prix = item.Prix,
                        Quantite = item.Quantite
                    };

                    // Charger le produit associé
                    var product = await _context.Products
                        .AsNoTracking()
                        .FirstOrDefaultAsync(p => p.ProductId == safeItem.ProductId);

                    if (product != null)
                    {
                        safeItem.Product = product;
                        Console.WriteLine($"  Produit associé: {product.Nom}");
                    }

                    Commande.Items.Add(safeItem);
                }

                Console.WriteLine($"\n=== CHARGEMENT MANUEL RÉUSSI ===");
                Console.WriteLine($"Commande: {Commande.NumeroCommande}");
                Console.WriteLine($"Items: {Commande.Items.Count}");

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n=== ERREUR CHARGEMENT MANUEL ===");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return StatusCode(500, $"Erreur de chargement: {ex.Message}");
            }
        }

        // AJOUT: Handler pour les détails depuis d'autres pages
        public async Task<IActionResult> OnGetDetailsAsync(int? id)
        {
            Console.WriteLine("\n=== COMMANDECONFIRMEE OnGetDetailsAsync ===");
            return await OnGetAsync(id);
        }
    }
}