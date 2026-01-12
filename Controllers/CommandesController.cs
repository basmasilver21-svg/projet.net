using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace GestionProduits.Controllers
{
    [Authorize]
    public class CommandesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CommandesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Commandes
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var commandes = await _context.Commandes
                .Where(c => c.UserId == userId)
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            return View(commandes);
        }

        // GET: Commandes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var commande = await _context.Commandes
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(m => m.CommandeId == id);

            if (commande == null)
            {
                return NotFound();
            }

            // Vérifier que la commande appartient à l'utilisateur connecté (sauf admin)
            if (!User.IsInRole("Admin") && commande.UserId != userId)
            {
                return Forbid();
            }

            return View(commande);
        }

        // GET: Admin/Commandes - Liste toutes les commandes pour les admins
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin(string statut, string searchString, int? page)
        {
            var commandes = _context.Commandes
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statut) && Enum.TryParse<StatutCommande>(statut, out var statutEnum))
            {
                commandes = commandes.Where(c => c.Statut == statutEnum);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                commandes = commandes.Where(c => 
                    c.NumeroCommande.Contains(searchString) ||
                    c.NomComplet.Contains(searchString) ||
                    c.Email.Contains(searchString));
            }

            ViewBag.Statut = statut;
            ViewBag.SearchString = searchString;

            const int pageSize = 20;
            int pageNumber = page ?? 1;
            
            var totalItems = await commandes.CountAsync();
            var items = await commandes
                .OrderByDescending(c => c.DateCommande)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            return View(items);
        }

        // POST: Commandes/UpdateStatut/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatut(int id, StatutCommande statut)
        {
            var commande = await _context.Commandes.FindAsync(id);
            if (commande == null)
            {
                return NotFound();
            }

            commande.Statut = statut;
            _context.Update(commande);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Statut de la commande {commande.NumeroCommande} mis à jour.";
            
            return RedirectToAction(nameof(Admin));
        }

        // GET: Commandes/Cancel/5
        public async Task<IActionResult> Cancel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var commande = await _context.Commandes
                .FirstOrDefaultAsync(m => m.CommandeId == id && m.UserId == userId);

            if (commande == null)
            {
                return NotFound();
            }

            // Vérifier si la commande peut être annulée
            if (commande.Statut != StatutCommande.EnAttente && commande.Statut != StatutCommande.Confirmee)
            {
                TempData["Error"] = "Cette commande ne peut plus être annulée.";
                return RedirectToAction(nameof(Details), new { id = commande.CommandeId });
            }

            return View(commande);
        }

        // POST: Commandes/Cancel/5
        [HttpPost, ActionName("Cancel")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var commande = await _context.Commandes
                .FirstOrDefaultAsync(c => c.CommandeId == id && c.UserId == userId);

            if (commande != null)
            {
                if (commande.Statut == StatutCommande.EnAttente || commande.Statut == StatutCommande.Confirmee)
                {
                    commande.Statut = StatutCommande.Annulee;
                    _context.Update(commande);
                    await _context.SaveChangesAsync();
                    
                    TempData["Success"] = "Commande annulée avec succès.";
                }
                else
                {
                    TempData["Error"] = "Cette commande ne peut plus être annulée.";
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}