using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionProduits.Models;

namespace GestionProduits.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<CommandeItem> CommandeItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuration Product
            builder.Entity<Product>()
                .Property(p => p.Prix)
                .HasColumnType("decimal(18,2)");

            // Configuration des relations pour Product
            builder.Entity<Product>()
                .HasOne(p => p.Fournisseur)
                .WithMany(f => f.Products)
                .HasForeignKey(p => p.FournisseurId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configuration Fournisseur
            builder.Entity<Fournisseur>()
                .HasIndex(f => f.Nom)
                .IsUnique();

            // Configuration Commande
            builder.Entity<Commande>()
                .Property(c => c.Total)
                .HasColumnType("decimal(18,2)");

            // ✅ AJOUTEZ CETTE CONFIGURATION POUR STATUT
            builder.Entity<Commande>()
                .Property(c => c.Statut)
                .HasConversion<int>();  // Convertir l'enum en int

            // Configuration CommandeItem
            builder.Entity<CommandeItem>()
                .Property(ci => ci.Prix)
                .HasColumnType("decimal(18,2)");

            // Relation entre Commande et CommandeItem
            builder.Entity<CommandeItem>()
                .HasOne(ci => ci.Commande)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relation entre CommandeItem et Product - UNIQUEMENT CETTE CONFIGURATION
            builder.Entity<CommandeItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CommandeItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}