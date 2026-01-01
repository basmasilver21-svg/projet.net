using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace GestionProduits.Models
{
    public enum StatutCommande
    {
        EnAttente = 0,
        Confirmee = 1,
        Expedition = 2,
        Livree = 3,
        Annulee = 4
    }

    public class Commande
    {
        public Commande()
        {
            DateCommande = DateTime.Now;
            Statut = StatutCommande.EnAttente;
            GenererNumeroCommande();
            Items = new List<CommandeItem>();
            NomComplet = string.Empty;
            Email = string.Empty;
            Adresse = string.Empty;
            Telephone = string.Empty;
            Ville = string.Empty;
            CodePostal = string.Empty;
            Notes = string.Empty;
            Total = 0;
        }

        // CHANGÉ: int → string
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Important pour l'auto-incrémentation
        public int CommandeId { get; set; } // GARDER int si vous voulez un ID auto-incrémenté

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }

        [Required]
        [Display(Name = "Numéro de commande")]
        public string NumeroCommande { get; set; }

        [Required]
        [Display(Name = "Date de commande")]
        [DataType(DataType.DateTime)]
        public DateTime DateCommande { get; set; }

        [Required]
        [Display(Name = "Nom complet")]
        [MaxLength(100)]
        public string NomComplet { get; set; }

        [Required]
        [Display(Name = "Email")]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [Display(Name = "Adresse")]
        [MaxLength(200)]
        public string Adresse { get; set; }

        [Display(Name = "Téléphone")]
        [Phone]
        [MaxLength(20)]
        public string Telephone { get; set; }

        [Display(Name = "Ville")]
        [MaxLength(50)]
        public string Ville { get; set; }

        [Display(Name = "Code postal")]
        [MaxLength(10)]
        public string CodePostal { get; set; }

        [Display(Name = "Notes")]
        [MaxLength(500)]
        public string Notes { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public StatutCommande Statut { get; set; }

        [Required]
        [Display(Name = "Total")]
        [DataType(DataType.Currency)]
        public decimal Total { get; set; }

        // Propriétés calculées
        [NotMapped]
        [Display(Name = "Total TTC")]
        public decimal TotalTTC => Total * 1.2m;

        [NotMapped]
        [Display(Name = "TVA (20%)")]
        public decimal Taxe => Total * 0.2m;

        [NotMapped]
        public string StatutTexte
        {
            get
            {
                return Statut switch
                {
                    StatutCommande.EnAttente => "En attente",
                    StatutCommande.Confirmee => "Confirmée",
                    StatutCommande.Expedition => "En cours d'expédition",
                    StatutCommande.Livree => "Livrée",
                    StatutCommande.Annulee => "Annulée",
                    _ => "Inconnu"
                };
            }
        }

        // Navigation properties
        public ICollection<CommandeItem> Items { get; set; }

        // Méthodes
        public void GenererNumeroCommande()
        {
            var now = DateTime.Now;
            var datePart = now.ToString("yyyyMMdd");
            var timePart = now.ToString("HHmmss");
            var guidPart = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();
            NumeroCommande = $"CMD-{datePart}-{timePart}-{guidPart}";
        }

        public decimal CalculerTotal()
        {
            Total = Items?.Sum(item => item.Prix * item.Quantite) ?? 0;
            return Total;
        }
    }

    public class CommandeItem
    {
        public CommandeItem()
        {
            Nom = string.Empty;
            Commande = null!;
            Product = null!;
        }

        [Key]
        public int CommandeItemId { get; set; }

        [Required]
        public int CommandeId { get; set; } // GARDER int si CommandeId est int

        [Required]
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Quantité")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1")]
        public int Quantite { get; set; }

        [Required]
        [Display(Name = "Prix unitaire")]
        [DataType(DataType.Currency)]
        public decimal Prix { get; set; }

        [Required]
        [Display(Name = "Nom")]
        [MaxLength(100)]
        public string Nom { get; set; }

        // Propriété calculée
        [NotMapped]
        [Display(Name = "Sous-total")]
        public decimal SousTotal => Prix * Quantite;

        // Navigation properties
        [ForeignKey("CommandeId")]
        public Commande Commande { get; set; }

        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    }
}