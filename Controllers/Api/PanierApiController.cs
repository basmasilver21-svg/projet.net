using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using GestionProduits.Services;
using GestionProduits.Data;
using GestionProduits.Models;

namespace GestionProduits.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PanierApiController : ControllerBase
    {
        private readonly IPanierService _panierService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public PanierApiController(IPanierService panierService, UserManager<IdentityUser> userManager, ApplicationDbContext context)
        {
            _panierService = panierService;
            _userManager = userManager;
            _context = context;
        }

        [HttpGet("count")]
        public IActionResult GetPanierCount()
        {
            var count = _panierService.GetNombreItems();
            return Ok(new { count });
        }

        [HttpPost("add")]
        public async Task<IActionResult> AjouterAuPanier([FromBody] AjouterPanierRequest request)
        {
            var product = await _context.Products.FindAsync(request.ProductId);

            if (product == null)
            {
                return NotFound(new { message = "Produit non trouvé" });
            }

            if (request.Quantite > product.Quantite)
            {
                return BadRequest(new { message = "Quantité demandée non disponible en stock" });
            }

            var panierItem = new PanierItem
            {
                ProductId = product.ProductId,
                Nom = product.Nom,
                Prix = product.Prix,
                Quantite = request.Quantite,
                ImageUrl = product.ImageUrl
            };

            _panierService.AjouterAuPanier(panierItem);
            
            var count = _panierService.GetNombreItems();
            
            return Ok(new { 
                message = $"{product.Nom} ajouté au panier",
                count = count
            });
        }

        [HttpPut("update")]
        public IActionResult ModifierQuantite([FromBody] ModifierQuantiteRequest request)
        {
            if (request.Quantite <= 0)
            {
                _panierService.RetirerDuPanier(request.ProductId);
            }
            else
            {
                _panierService.MettreAJourQuantite(request.ProductId, request.Quantite);
            }

            var count = _panierService.GetNombreItems();
            var total = _panierService.GetTotalPrix();

            return Ok(new { 
                count = count,
                total = total.ToString("C")
            });
        }

        [HttpDelete("remove/{productId}")]
        public IActionResult SupprimerDuPanier(int productId)
        {
            _panierService.RetirerDuPanier(productId);
            
            var count = _panierService.GetNombreItems();
            var total = _panierService.GetTotalPrix();

            return Ok(new { 
                count = count,
                total = total.ToString("C")
            });
        }
    }

    public class AjouterPanierRequest
    {
        public int ProductId { get; set; }
        public int Quantite { get; set; } = 1;
    }

    public class ModifierQuantiteRequest
    {
        public int ProductId { get; set; }
        public int Quantite { get; set; }
    }
}