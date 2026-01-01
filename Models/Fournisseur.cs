using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionProduits.Models
{
    public class Fournisseur
    {
        [Key]
        public int FournisseurId { get; set; }

        [Required(ErrorMessage = "Le nom du fournisseur est obligatoire")]
        [MaxLength(100)]
        [Display(Name = "Nom du fournisseur")]
        public string Nom { get; set; }

        [MaxLength(200)]
        [Display(Name = "Adresse")]
        public string Adresse { get; set; }

        [Phone(ErrorMessage = "Format de téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; }

        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        // Navigation property (un fournisseur peut avoir plusieurs produits)
        public ICollection<Product> Products { get; set; } = new List<Product>();

        // Propriété calculée pour afficher le nombre de produits
        [NotMapped]
        public int NombreProduits { get; set; }
    }
}