using System.ComponentModel.DataAnnotations;

namespace GestionProduits.Models
{
    public class PanierItem
    {
        public int ProductId { get; set; }

        [Required]
        public string Nom { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Prix { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1")]
        public int Quantite { get; set; } = 1;

        public string? ImageUrl { get; set; }

        public decimal Total => Prix * Quantite;

        public DateTime DateAjout { get; set; } = DateTime.Now;
    }
}