using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RegisterModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<RegisterModel> logger,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _roleManager = roleManager;
        }

        // CHANGEMENT : On ne passe plus par InputModel, mais par des paramètres directs
        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [BindProperty]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; }

        public string ReturnUrl { get; set; }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/Products/Index");
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/Products/Index");

            _logger.LogInformation("DEBUG: Tentative d'inscription avec Email={Email}, Password={Password}",
                Email, string.IsNullOrEmpty(Password) ? "null" : "***");

            // Validation manuelle
            if (string.IsNullOrEmpty(Email))
            {
                ModelState.AddModelError("Email", "L'adresse email est obligatoire");
            }
            else if (!new EmailAddressAttribute().IsValid(Email))
            {
                ModelState.AddModelError("Email", "Veuillez entrer une adresse email valide");
            }

            if (string.IsNullOrEmpty(Password))
            {
                ModelState.AddModelError("Password", "Le mot de passe est obligatoire");
            }
            else if (Password.Length < 6)
            {
                ModelState.AddModelError("Password", "Le mot de passe doit contenir au moins 6 caractères");
            }

            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Les mots de passe ne correspondent pas");
            }

            if (ModelState.IsValid)
            {
                _logger.LogInformation("Validation réussie pour {Email}", Email);

                var user = new IdentityUser
                {
                    UserName = Email,
                    Email = Email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Compte créé avec succès pour {Email}", Email);

                    // S'assurer que le rôle "User" existe
                    if (!await _roleManager.RoleExistsAsync("User"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("User"));
                        _logger.LogInformation("Rôle 'User' créé");
                    }

                    // Attribuer le rôle "User"
                    await _userManager.AddToRoleAsync(user, "User");

                    // Connecter automatiquement
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    TempData["SuccessMessage"] = $"Félicitations {Email} ! Compte créé avec succès.";
                    return LocalRedirect(returnUrl);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                    _logger.LogError("Erreur création utilisateur: {Code} - {Description}",
                        error.Code, error.Description);
                }
            }
            else
            {
                _logger.LogWarning("Données de formulaire invalides");
                foreach (var key in ModelState.Keys)
                {
                    foreach (var error in ModelState[key].Errors)
                    {
                        _logger.LogWarning("Erreur validation {Key}: {Error}", key, error.ErrorMessage);
                    }
                }
            }

            return Page();
        }
    }
}