using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Data;
using GestionProduits.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace GestionProduits.Pages.Products
{
    [Authorize(Roles = "Admin,User")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public PaginatedList<Product> Products { get; set; }

        [BindProperty(SupportsGet = true)]
        public string CurrentFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string CurrentSort { get; set; }

        [BindProperty(SupportsGet = true)]
        public string CategorieFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string FournisseurFilter { get; set; }

        public List<SelectListItem> Categories { get; set; }
        public List<SelectListItem> FournisseursList { get; set; }

        public string NameSort { get; set; }
        public string PriceSort { get; set; }
        public string DateSort { get; set; }
        public string FournisseurSort { get; set; }

        public async Task OnGetAsync(string sortOrder, string currentFilter,
                                     string searchString, string categorie,
                                     string fournisseur, int? pageIndex)
        {
            // CODE DE DÉBOGAGE - AJOUTÉ AU DÉBUT DE LA MÉTHODE
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser != null)
            {
                var userRoles = await _userManager.GetRolesAsync(currentUser);
                Console.WriteLine($" [DEBUG Index] Utilisateur: {currentUser.Email}");
                Console.WriteLine($" [DEBUG Index] Rôles: {string.Join(", ", userRoles)}");
                Console.WriteLine($" [DEBUG Index] Nombre de rôles: {userRoles.Count}");
                Console.WriteLine($" [DEBUG Index] Est authentifié: {User.Identity?.IsAuthenticated}");

                // Afficher également dans la sortie de débogage
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Utilisateur: {currentUser.Email}");
                System.Diagnostics.Debug.WriteLine($"[DEBUG] Rôles: {string.Join(", ", userRoles)}");

                // Stocker les infos dans ViewData pour affichage dans la page (optionnel)
                ViewData["DebugUser"] = currentUser.Email;
                ViewData["DebugRoles"] = string.Join(", ", userRoles);
            }
            else
            {
                Console.WriteLine(" [DEBUG Index] Aucun utilisateur connecté");
                System.Diagnostics.Debug.WriteLine("[DEBUG] Aucun utilisateur connecté");
            }
            // FIN DU CODE DE DÉBOGAGE

            CurrentSort = sortOrder;
            NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            PriceSort = sortOrder == "Price" ? "price_desc" : "Price";
            DateSort = sortOrder == "Date" ? "date_desc" : "Date";
            FournisseurSort = sortOrder == "Fournisseur" ? "fournisseur_desc" : "Fournisseur";

            if (searchString != null)
            {
                pageIndex = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            CurrentFilter = searchString;
            CategorieFilter = categorie;
            FournisseurFilter = fournisseur;

            IQueryable<Product> productsIQ = _context.Products
                .Include(p => p.Fournisseur) // IMPORTANT : Inclure les fournisseurs
                .AsQueryable();

            // Filtrage par recherche
            if (!string.IsNullOrEmpty(searchString))
            {
                productsIQ = productsIQ.Where(p =>
                    p.Nom.Contains(searchString) ||
                    p.Description.Contains(searchString) ||
                    (p.Fournisseur != null && p.Fournisseur.Nom.Contains(searchString)));
            }

            // Filtrage par catégorie
            if (!string.IsNullOrEmpty(categorie))
            {
                productsIQ = productsIQ.Where(p => p.Categorie == categorie);
            }

            // Filtrage par fournisseur
            if (!string.IsNullOrEmpty(fournisseur) && int.TryParse(fournisseur, out int fournisseurId))
            {
                productsIQ = productsIQ.Where(p => p.FournisseurId == fournisseurId);
            }

            // Récupérer toutes les catégories distinctes pour le filtre
            var categoriesList = await _context.Products
                .Select(p => p.Categorie)
                .Distinct()
                .Where(c => !string.IsNullOrEmpty(c))
                .OrderBy(c => c)
                .ToListAsync();

            // Convertir en SelectListItem
            Categories = categoriesList
                .Select(c => new SelectListItem
                {
                    Value = c,
                    Text = c,
                    Selected = c == categorie
                })
                .ToList();

            // Récupérer tous les fournisseurs pour le filtre
            var fournisseurs = await _context.Fournisseurs
                .OrderBy(f => f.Nom)
                .ToListAsync();

            FournisseursList = fournisseurs
                .Select(f => new SelectListItem
                {
                    Value = f.FournisseurId.ToString(),
                    Text = f.Nom,
                    Selected = f.FournisseurId.ToString() == fournisseur
                })
                .ToList();

            // Tri
            productsIQ = sortOrder switch
            {
                "name_desc" => productsIQ.OrderByDescending(p => p.Nom),
                "Price" => productsIQ.OrderBy(p => p.Prix),
                "price_desc" => productsIQ.OrderByDescending(p => p.Prix),
                "Date" => productsIQ.OrderBy(p => p.DateAjout),
                "date_desc" => productsIQ.OrderByDescending(p => p.DateAjout),
                "Fournisseur" => productsIQ.OrderBy(p => p.Fournisseur != null ? p.Fournisseur.Nom : ""),
                "fournisseur_desc" => productsIQ.OrderByDescending(p => p.Fournisseur != null ? p.Fournisseur.Nom : ""),
                _ => productsIQ.OrderBy(p => p.Nom),
            };

            // Vérifier si l'utilisateur est admin
            var user = await _userManager.GetUserAsync(User);
            var isAdmin = user != null && await _userManager.IsInRoleAsync(user, "Admin");

            // Log de débogage supplémentaire
            Console.WriteLine($" [DEBUG Index] isAdmin: {isAdmin}");
            System.Diagnostics.Debug.WriteLine($"[DEBUG] isAdmin: {isAdmin}");

            // Si utilisateur simple, ne montrer que les produits en stock
            if (!isAdmin)
            {
                productsIQ = productsIQ.Where(p => p.Quantite > 0);
                Console.WriteLine($" [DEBUG Index] Filtrage: ne montrer que les produits en stock");
                System.Diagnostics.Debug.WriteLine("[DEBUG] Filtrage: produits en stock seulement");
            }

            // Pagination
            int pageSize = 10; // Nombre d'éléments par page
            Products = await PaginatedList<Product>.CreateAsync(
                productsIQ.AsNoTracking(), pageIndex ?? 1, pageSize);

            // Log final
            Console.WriteLine($" [DEBUG Index] {Products.Count} produits chargés");
            System.Diagnostics.Debug.WriteLine($"[DEBUG] {Products.Count} produits chargés");
        }
    }

    // Classe helper pour la pagination
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            this.AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public static async Task<PaginatedList<T>> CreateAsync(
            IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}