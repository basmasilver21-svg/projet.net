using System.ComponentModel.DataAnnotations;
using GestionProduits.Models;

namespace GestionProduits.ViewModels
{
    /// <summary>
    /// ViewModel pour la gestion des produits
    /// </summary>
    public class ProductViewModel : BaseViewModel
    {
        [Required(ErrorMessage = "Le nom du produit est requis")]
        [Display(Name = "Nom du produit")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        public string Nom { get; set; } = string.Empty;

        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "La description ne peut pas dépasser 500 caractères")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le prix est requis")]
        [Display(Name = "Prix")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La quantité en stock est requise")]
        [Display(Name = "Quantité en stock")]
        [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
        public int QuantiteEnStock { get; set; }

        [Display(Name = "Catégorie")]
        public int? CategorieId { get; set; }

        [Display(Name = "Fournisseur")]
        public int? FournisseurId { get; set; }

        [Display(Name = "Image")]
        public string? ImageFileName { get; set; }

        // Propriétés de navigation pour l'affichage
        public Categorie? Categorie { get; set; }
        public Fournisseur? Fournisseur { get; set; }

        // Pour le formulaire de téléchargement d'image
        [Display(Name = "Fichier image")]
        public IFormFile? ImageFile { get; set; }
    }
}