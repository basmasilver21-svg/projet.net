using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace GestionProduits.Pages.Commandes
{
    [Authorize(Roles = "Admin,User")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Commande> Commandes { get; set; } = new List<Commande>();

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string StatutFilter { get; set; } // Gardez en string pour le filtre HTML

        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; }

        public async Task OnGetAsync()
        {
            IQueryable<Commande> commandesQuery = _context.Commandes
                .Include(c => c.Items)
                .Include(c => c.User)
                .AsQueryable();

            // Pour les utilisateurs non-admins, ne montrer que leurs commandes
            if (!User.IsInRole("Admin"))
            {
                var userId = _userManager.GetUserId(User);
                commandesQuery = commandesQuery.Where(c => c.UserId == userId);
            }

            // Filtre par recherche
            if (!string.IsNullOrEmpty(SearchString))
            {
                commandesQuery = commandesQuery.Where(c =>
                    c.NumeroCommande.Contains(SearchString) ||
                    c.NomComplet.Contains(SearchString) ||
                    c.Email.Contains(SearchString) ||
                    c.Telephone.Contains(SearchString));
            }

            // Filtre par statut - CONVERSION string vers enum
            if (!string.IsNullOrEmpty(StatutFilter))
            {
                if (Enum.TryParse<StatutCommande>(StatutFilter.Replace(" ", ""), out var statutEnum))
                {
                    commandesQuery = commandesQuery.Where(c => c.Statut == statutEnum);
                }
            }

            // Tri
            switch (SortOrder)
            {
                case "date_asc":
                    commandesQuery = commandesQuery.OrderBy(c => c.DateCommande);
                    break;
                case "date_desc":
                    commandesQuery = commandesQuery.OrderByDescending(c => c.DateCommande);
                    break;
                case "total_asc":
                    commandesQuery = commandesQuery.OrderBy(c => c.Total);
                    break;
                case "total_desc":
                    commandesQuery = commandesQuery.OrderByDescending(c => c.Total);
                    break;
                case "nom_asc":
                    commandesQuery = commandesQuery.OrderBy(c => c.NomComplet);
                    break;
                case "nom_desc":
                    commandesQuery = commandesQuery.OrderByDescending(c => c.NomComplet);
                    break;
                default:
                    commandesQuery = commandesQuery.OrderByDescending(c => c.DateCommande);
                    break;
            }

            Commandes = await commandesQuery.ToListAsync();
        }

        public async Task<IActionResult> OnPostChangerStatutAsync(int id, string nouveauStatut)
        {
            var commande = await _context.Commandes.FindAsync(id);
            if (commande == null)
            {
                return NotFound();
            }

            // Vérifier que l'utilisateur est admin ou propriétaire de la commande
            if (!User.IsInRole("Admin") && commande.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            // CONVERSION string vers enum
            if (Enum.TryParse<StatutCommande>(nouveauStatut.Replace(" ", ""), out var statutEnum))
            {
                commande.Statut = statutEnum;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Statut de la commande #{commande.NumeroCommande} mis à jour en '{commande.StatutTexte}'";
            }
            else
            {
                TempData["ErrorMessage"] = "Statut invalide";
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostSupprimerAsync(int id)
        {
            var commande = await _context.Commandes
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.CommandeId == id);

            if (commande == null)
            {
                return NotFound();
            }

            // Vérifier que l'utilisateur est admin ou propriétaire de la commande
            if (!User.IsInRole("Admin") && commande.UserId != _userManager.GetUserId(User))
            {
                return Forbid();
            }

            try
            {
                // Supprimer d'abord les items
                _context.CommandeItems.RemoveRange(commande.Items);
                // Puis la commande
                _context.Commandes.Remove(commande);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Commande #{commande.NumeroCommande} supprimée avec succès";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Erreur lors de la suppression: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}