using System.ComponentModel.DataAnnotations;

namespace GestionProduits.Models
{
    public class Panier
    {
        public List<PanierItem> Items { get; set; } = new List<PanierItem>();

        public int TotalItems => Items.Sum(i => i.Quantite);

        public decimal TotalPrix => Items.Sum(i => i.Total);

        public void AjouterItem(PanierItem item)
        {
            var existingItem = Items.FirstOrDefault(i => i.ProductId == item.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantite += item.Quantite;
            }
            else
            {
                Items.Add(item);
            }
        }

        public void RetirerItem(int productId)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void MettreAJourQuantite(int productId, int quantite)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                item.Quantite = quantite;
            }
        }

        public void Vider()
        {
            Items.Clear();
        }
    }
}