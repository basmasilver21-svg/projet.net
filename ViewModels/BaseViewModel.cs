using System.ComponentModel.DataAnnotations;

namespace GestionProduits.ViewModels
{
    /// <summary>
    /// Classe de base pour tous les ViewModels
    /// </summary>
    public abstract class BaseViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;
        
        [Display(Name = "Date de modification")]
        public DateTime? DateModification { get; set; }
    }
}