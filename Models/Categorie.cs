using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionProduits.Models
{
    public class Categorie
    {
        [Key]
        public int CategorieId { get; set; }

        [Required]
        [Display(Name = "Nom de la catégorie")]
        public string NomCategorie { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        // Navigation property
        public ICollection<Product> Products { get; set; }
    }
}