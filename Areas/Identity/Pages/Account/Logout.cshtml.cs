using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace GestionProduits.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LogoutModel> _logger;

        public LogoutModel(SignInManager<IdentityUser> signInManager, ILogger<LogoutModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        public void OnGet()
        {
            // Page vide pour l'affichage du formulaire
        }

        public async Task<IActionResult> OnPost(string returnUrl = null)
        {
            if (_signInManager.IsSignedIn(User))
            {
                var userName = User.Identity?.Name;

                await _signInManager.SignOutAsync();

                _logger.LogInformation("Utilisateur {UserName} déconnecté", userName);

                // Message de succès
                TempData["SuccessMessage"] = "Vous avez été déconnecté avec succès.";
            }

            if (returnUrl != null)
            {
                return LocalRedirect(returnUrl);
            }
            else
            {
                return RedirectToPage("/Products/Index");
            }
        }
    }
}