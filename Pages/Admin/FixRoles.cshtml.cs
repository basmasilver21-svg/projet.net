using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace GestionProduits.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class FixRolesModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public FixRolesModel(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> OnPostAddUserRoleAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                await _userManager.AddToRoleAsync(user, "User");
                TempData["SuccessMessage"] = $"Rôle 'User' ajouté à {user.Email}";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddAdminRoleAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["SuccessMessage"] = $"Rôle 'Admin' ajouté à {user.Email}";
            }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostFixAllUsersAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            int fixedCount = 0;

            // S'assurer que les rôles existent
            if (!await _roleManager.RoleExistsAsync("User"))
                await _roleManager.CreateAsync(new IdentityRole("User"));

            if (!await _roleManager.RoleExistsAsync("Admin"))
                await _roleManager.CreateAsync(new IdentityRole("Admin"));

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Count == 0)
                {
                    if (user.Email == "admin@example.com")
                    {
                        await _userManager.AddToRoleAsync(user, "Admin");
                    }
                    else
                    {
                        await _userManager.AddToRoleAsync(user, "User");
                    }
                    fixedCount++;
                }
            }

            TempData["SuccessMessage"] = $"{fixedCount} utilisateurs fixés avec des rôles";
            return RedirectToPage();
        }
    }
}