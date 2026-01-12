using GestionProduits.Data;
using GestionProduits.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configuration Identity - SIMPLIFI�E
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    // Options simplifi�es pour le d�veloppement
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 3;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// Ajouter Razor Pages
builder.Services.AddRazorPages();

// AJOUT: Services suppl�mentaires n�cessaires
builder.Services.AddScoped<UserManager<IdentityUser>>();
builder.Services.AddScoped<SignInManager<IdentityUser>>();

// AJOUT: Logging
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
});

// AJOUT: Services de validation (sans AddRazorRuntimeCompilation)
builder.Services.AddControllersWithViews();

// Ajouter le service d'images
builder.Services.AddScoped<IImageService, ImageService>();

// AJOUT: Service pour l'acc�s au HttpContext
builder.Services.AddHttpContextAccessor();

// AJOUT: Service pour le panier
builder.Services.AddScoped<IPanierService, PanierService>();

// AJOUT: Configuration de la session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".GestionProduits.Session";
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Configuration de l'autorisation
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy => policy.RequireRole("Admin"));
    options.AddPolicy("RequireUser", policy => policy.RequireRole("User", "Admin"));
});

// AJOUT: Configuration Antiforgery
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.SuppressXFrameOptionsHeader = false;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();

    // AJOUT: Activer le rechargement des fichiers Razor en d�veloppement
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// AJOUT: Middleware pour la session (doit �tre avant Authentication et Authorization)
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Configuration des routes
app.MapRazorPages();

// Routes MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Routes API
app.MapControllers();

// Route par d�faut - rediriger vers Home au lieu de Login
app.MapGet("/", () => Results.Redirect("/Home"));

// Route de test
app.MapGet("/test", () => "Application fonctionnelle");

// Route pour tester Identity
app.MapGet("/test-identity", () => "Test Identity OK");

// Route pour tester la session
app.MapGet("/test-session", async (HttpContext context) =>
{
    var sessionId = context.Session.Id;
    var panierCount = context.Session.GetInt32("PanierCount") ?? 0;
    var sessionKeys = context.Session.Keys.ToList();

    return $"Session ID: {sessionId}, PanierCount: {panierCount}, Keys: {string.Join(", ", sessionKeys)}";
});

// Route pour tester la base de donn�es
app.MapGet("/test-db", async (ApplicationDbContext context) =>
{
    try
    {
        var commandesCount = await context.Commandes.CountAsync();
        var produitsCount = await context.Products.CountAsync();
        var usersCount = await context.Users.CountAsync();

        return $"Base de donn�es OK - Commandes: {commandesCount}, Produits: {produitsCount}, Utilisateurs: {usersCount}";
    }
    catch (Exception ex)
    {
        return $"Erreur base de donn�es: {ex.Message}";
    }
});

// Route pour vider la session (d�bogage)
app.MapGet("/clear-session", (HttpContext context) =>
{
    context.Session.Clear();
    return "Session vid�e";
});

// Initialiser les r�les et la base de donn�es
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Appliquer les migrations
        Console.WriteLine("Application des migrations...");
        await context.Database.MigrateAsync();
        Console.WriteLine(" Migrations appliqu�es");

        // Cr�er les r�les
        Console.WriteLine("\nCr�ation des r�les...");
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            Console.WriteLine(" R�le Admin cr��");
        }

        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
            Console.WriteLine(" R�le User cr��");
        }

        // Cr�er admin par d�faut
        Console.WriteLine("\nCr�ation de l'administrateur par d�faut...");
        var adminEmail = "admin@example.com";
        var adminPassword = "Admin123!";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine($" Admin {adminEmail} cr��");
            }
            else
            {
                Console.WriteLine($" Erreur cr�ation admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            // S'assurer que l'admin a le r�le Admin
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine($" R�le Admin ajout� � {adminEmail}");
            }
            else
            {
                Console.WriteLine($" Admin {adminEmail} existe d�j�");
            }
        }

        // Cr�er un utilisateur test
        Console.WriteLine("\nCr�ation d'un utilisateur test...");
        var testEmail = "user@example.com";
        var testPassword = "User123!";
        var testUser = await userManager.FindByEmailAsync(testEmail);

        if (testUser == null)
        {
            testUser = new IdentityUser
            {
                UserName = testEmail,
                Email = testEmail,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(testUser, testPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(testUser, "User");
                Console.WriteLine($" Utilisateur {testEmail} cr��");
            }
            else
            {
                Console.WriteLine($" Erreur cr�ation utilisateur: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // V�rifier la structure de la base de donn�es
        Console.WriteLine("\nV�rification de la structure de la base de donn�es...");
        try
        {
            var tables = new List<string>
            {
                "AspNetUsers", "AspNetRoles", "AspNetUserRoles",
                "Products", "Categories", "Fournisseurs",
                "Commandes", "CommandeItems"
            };

            foreach (var table in tables)
            {
                try
                {
                    var sql = $"SELECT COUNT(*) FROM {table}";
                    var count = await context.Database.ExecuteSqlRawAsync(sql);
                    Console.WriteLine($" Table {table}: OK");
                }
                catch
                {
                    Console.WriteLine($" Table {table}: Manquante");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Erreur v�rification tables: {ex.Message}");
        }

        // Afficher tous les utilisateurs
        Console.WriteLine("\n Utilisateurs enregistr�s:");
        var allUsers = await userManager.Users.ToListAsync();
        foreach (var user in allUsers)
        {
            var roles = await userManager.GetRolesAsync(user);
            Console.WriteLine($"  � {user.Email} : [{string.Join(", ", roles)}]");
        }

        // Statistiques de la base de donn�es
        Console.WriteLine("\n Statistiques de la base de donn�es:");
        var produitsCount = await context.Products.CountAsync();
        var commandesCount = await context.Commandes.CountAsync();
        var fournisseursCount = await context.Fournisseurs.CountAsync();

        Console.WriteLine($"  � Produits: {produitsCount}");
        Console.WriteLine($"  � Commandes: {commandesCount}");
        Console.WriteLine($"  � Fournisseurs: {fournisseursCount}");

        Console.WriteLine("\n Initialisation termin�e avec succ�s!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n Erreur lors de l'initialisation:");
        Console.WriteLine($"   Message: {ex.Message}");

        if (ex.InnerException != null)
        {
            Console.WriteLine($"   Inner Exception: {ex.InnerException.Message}");
        }

        Console.WriteLine($"\n   StackTrace: {ex.StackTrace}");

        // Afficher plus de d�tails pour le d�bogage
        Console.WriteLine("\n Conseils de d�bogage:");
        Console.WriteLine("   1. V�rifiez la cha�ne de connexion dans appsettings.json");
        Console.WriteLine("   2. Assurez-vous que SQL Server est en cours d'ex�cution");
        Console.WriteLine("   3. V�rifiez les migrations en ex�cutant: dotnet ef database update");
        Console.WriteLine("   4. V�rifiez les logs d'erreur pour plus de d�tails");
    }
}

Console.WriteLine("\n D�marrage de l'application...");
app.Run();