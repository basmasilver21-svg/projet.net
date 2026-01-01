using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionProduits.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [MaxLength(80)]
        [Display(Name = "Nom du produit")]
        public string Nom { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        [DataType(DataType.Currency)]
        [Display(Name = "Prix")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
        [Display(Name = "Quantité en stock")]
        public int Quantite { get; set; }

        [Required(ErrorMessage = "La catégorie est obligatoire")]
        [Display(Name = "Catégorie")]
        public string Categorie { get; set; }

        // Changé de ImageURL à ImageFileName pour stocker le nom du fichier
        [Display(Name = "Image")]
        public string? ImageFileName { get; set; }

        [Display(Name = "Date d'ajout")]
        [DataType(DataType.Date)]
        public DateTime DateAjout { get; set; } = DateTime.Now;

        // Relation avec Fournisseur
        [Display(Name = "Fournisseur")]
        public int? FournisseurId { get; set; }

        [ForeignKey("FournisseurId")]
        public Fournisseur? Fournisseur { get; set; }

        // Propriété non mappée pour l'upload de fichier
        [NotMapped]
        [Display(Name = "Image du produit")]
        public IFormFile? ImageFile { get; set; }

        // Propriété calculée pour l'URL complète de l'image
        [NotMapped]
        public string ImageUrl => !string.IsNullOrEmpty(ImageFileName)
            ? $"/uploads/products/{ImageFileName}"
            : "/images/no-image.png";

        // Propriétés pour la gestion du panier
        [NotMapped]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1")]
        [Display(Name = "Quantité dans le panier")]
        public int QuantitePanier { get; set; } = 1;

        [NotMapped]
        [Display(Name = "Total")]
        [DataType(DataType.Currency)]
        public decimal TotalPanier => Prix * QuantitePanier;

        [NotMapped]
        public bool InPanier { get; set; }

        // AJOUT: Relation avec CommandeItem (un produit peut être dans plusieurs commandes)
        [InverseProperty("Product")]
        public ICollection<CommandeItem> CommandeItems { get; set; } = new List<CommandeItem>();
    }
}