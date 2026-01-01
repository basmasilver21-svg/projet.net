using GestionProduits.Models;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Linq;

namespace GestionProduits.Services
{
    public interface IPanierService
    {
        Panier GetPanier();
        void AjouterAuPanier(PanierItem item);
        void RetirerDuPanier(int productId);
        void MettreAJourQuantite(int productId, int quantite);
        void ViderPanier();
        int GetNombreItems();
        decimal GetTotalPrix();
    }

    public class PanierService : IPanierService
    {
        private const string PanierSessionKey = "Panier";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PanierService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private HttpContext HttpContext => _httpContextAccessor.HttpContext;

        public Panier GetPanier()
        {
            try
            {
                var session = HttpContext?.Session;
                if (session == null)
                {
                    return new Panier();
                }

                var panierJson = session.GetString(PanierSessionKey);

                if (string.IsNullOrEmpty(panierJson))
                {
                    return new Panier();
                }

                var panier = JsonSerializer.Deserialize<Panier>(panierJson);
                return panier ?? new Panier();
            }
            catch
            {
                return new Panier();
            }
        }

        public void AjouterAuPanier(PanierItem item)
        {
            var panier = GetPanier();
            panier.AjouterItem(item);
            SavePanier(panier);
        }

        public void RetirerDuPanier(int productId)
        {
            var panier = GetPanier();
            panier.RetirerItem(productId);
            SavePanier(panier);
        }

        public void MettreAJourQuantite(int productId, int quantite)
        {
            var panier = GetPanier();
            panier.MettreAJourQuantite(productId, quantite);
            SavePanier(panier);
        }

        public void ViderPanier()
        {
            SavePanier(new Panier());
        }

        public int GetNombreItems()
        {
            var panier = GetPanier();
            return panier?.Items?.Sum(i => i.Quantite) ?? 0;
        }

        public decimal GetTotalPrix()
        {
            var panier = GetPanier();
            return panier?.Items?.Sum(i => i.Total) ?? 0;
        }

        private void SavePanier(Panier panier)
        {
            try
            {
                var session = HttpContext?.Session;
                if (session != null)
                {
                    var panierJson = JsonSerializer.Serialize(panier);
                    session.SetString(PanierSessionKey, panierJson);
                }
            }
            catch
            {
                // Ignorer les erreurs de session
            }
        }
    }
}