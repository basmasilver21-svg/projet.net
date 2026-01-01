using System.ComponentModel.DataAnnotations;
using GestionProduits.Models;

namespace GestionProduits.ViewModels
{
    /// <summary>
    /// ViewModel pour la gestion des commandes
    /// </summary>
    public class CommandeViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "L'ID utilisateur est requis")]
        [Display(Name = "Utilisateur")]
        public string UserId { get; set; } = string.Empty;

        [Display(Name = "Date de commande")]
        public DateTime DateCommande { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le montant total est requis")]
        [Display(Name = "Montant total")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à 0")]
        public decimal MontantTotal { get; set; }

        [Display(Name = "Statut")]
        public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

        [Required(ErrorMessage = "L'adresse de livraison est requise")]
        [Display(Name = "Adresse de livraison")]
        [StringLength(200, ErrorMessage = "L'adresse ne peut pas dépasser 200 caractères")]
        public string AdresseLivraison { get; set; } = string.Empty;

        [Display(Name = "Téléphone")]
        [StringLength(20, ErrorMessage = "Le numéro de téléphone ne peut pas dépasser 20 caractères")]
        public string? Telephone { get; set; }

        [Display(Name = "Commentaires")]
        [StringLength(500, ErrorMessage = "Les commentaires ne peuvent pas dépasser 500 caractères")]
        public string? Commentaires { get; set; }

        // Liste des articles de la commande
        public List<CommandeItemViewModel> Items { get; set; } = new List<CommandeItemViewModel>();
    }

    /// <summary>
    /// ViewModel pour les articles d'une commande
    /// </summary>
    public class CommandeItemViewModel
    {
        public int ProductId { get; set; }
        
        [Display(Name = "Produit")]
        public string ProductNom { get; set; } = string.Empty;
        
        [Display(Name = "Prix unitaire")]
        public decimal PrixUnitaire { get; set; }
        
        [Display(Name = "Quantité")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1")]
        public int Quantite { get; set; }
        
        [Display(Name = "Sous-total")]
        public decimal SousTotal => PrixUnitaire * Quantite;
    }
}