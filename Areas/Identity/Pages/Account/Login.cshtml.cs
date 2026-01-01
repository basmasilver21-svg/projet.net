using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace GestionProduits.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<IdentityUser> signInManager, ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        // Paramètres directs
        [BindProperty]
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Le mot de passe est requis")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [BindProperty]
        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/Products/Index");
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/Products/Index");

            _logger.LogInformation("Tentative de connexion pour {Email}", Email);

            // Validation automatique via les attributs
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Formulaire invalide");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(
                Email, Password, RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                _logger.LogInformation("Connexion réussie pour {Email}", Email);
                TempData["SuccessMessage"] = $"Bonjour {Email} !";
                return LocalRedirect(returnUrl);
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("Compte bloqué: {Email}", Email);
                ModelState.AddModelError(string.Empty, "Compte temporairement bloqué");
            }
            else
            {
                _logger.LogWarning("Échec connexion: {Email}", Email);
                ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect");
            }

            return Page();
        }
    }
}