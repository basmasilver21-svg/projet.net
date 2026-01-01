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

// Configuration Identity - SIMPLIFIÉE
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    // Options simplifiées pour le développement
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

// AJOUT: Services supplémentaires nécessaires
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

// AJOUT: Service pour l'accès au HttpContext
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

    // AJOUT: Activer le rechargement des fichiers Razor en développement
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

// AJOUT: Middleware pour la session (doit être avant Authentication et Authorization)
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

// Configuration des routes
app.MapRazorPages();

// Route par défaut
app.MapGet("/", () => Results.Redirect("/Identity/Account/Login"));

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

// Route pour tester la base de données
app.MapGet("/test-db", async (ApplicationDbContext context) =>
{
    try
    {
        var commandesCount = await context.Commandes.CountAsync();
        var produitsCount = await context.Products.CountAsync();
        var usersCount = await context.Users.CountAsync();

        return $"Base de données OK - Commandes: {commandesCount}, Produits: {produitsCount}, Utilisateurs: {usersCount}";
    }
    catch (Exception ex)
    {
        return $"Erreur base de données: {ex.Message}";
    }
});

// Route pour vider la session (débogage)
app.MapGet("/clear-session", (HttpContext context) =>
{
    context.Session.Clear();
    return "Session vidée";
});

// Initialiser les rôles et la base de données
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
        Console.WriteLine(" Migrations appliquées");

        // Créer les rôles
        Console.WriteLine("\nCréation des rôles...");
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            Console.WriteLine(" Rôle Admin créé");
        }

        if (!await roleManager.RoleExistsAsync("User"))
        {
            await roleManager.CreateAsync(new IdentityRole("User"));
            Console.WriteLine(" Rôle User créé");
        }

        // Créer admin par défaut
        Console.WriteLine("\nCréation de l'administrateur par défaut...");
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
                Console.WriteLine($" Admin {adminEmail} créé");
            }
            else
            {
                Console.WriteLine($" Erreur création admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
        else
        {
            // S'assurer que l'admin a le rôle Admin
            if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine($" Rôle Admin ajouté à {adminEmail}");
            }
            else
            {
                Console.WriteLine($" Admin {adminEmail} existe déjà");
            }
        }

        // Créer un utilisateur test
        Console.WriteLine("\nCréation d'un utilisateur test...");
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
                Console.WriteLine($" Utilisateur {testEmail} créé");
            }
            else
            {
                Console.WriteLine($" Erreur création utilisateur: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // Vérifier la structure de la base de données
        Console.WriteLine("\nVérification de la structure de la base de données...");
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
            Console.WriteLine($" Erreur vérification tables: {ex.Message}");
        }

        // Afficher tous les utilisateurs
        Console.WriteLine("\n Utilisateurs enregistrés:");
        var allUsers = await userManager.Users.ToListAsync();
        foreach (var user in allUsers)
        {
            var roles = await userManager.GetRolesAsync(user);
            Console.WriteLine($"  • {user.Email} : [{string.Join(", ", roles)}]");
        }

        // Statistiques de la base de données
        Console.WriteLine("\n Statistiques de la base de données:");
        var produitsCount = await context.Products.CountAsync();
        var commandesCount = await context.Commandes.CountAsync();
        var fournisseursCount = await context.Fournisseurs.CountAsync();

        Console.WriteLine($"  • Produits: {produitsCount}");
        Console.WriteLine($"  • Commandes: {commandesCount}");
        Console.WriteLine($"  • Fournisseurs: {fournisseursCount}");

        Console.WriteLine("\n Initialisation terminée avec succès!");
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

        // Afficher plus de détails pour le débogage
        Console.WriteLine("\n Conseils de débogage:");
        Console.WriteLine("   1. Vérifiez la chaîne de connexion dans appsettings.json");
        Console.WriteLine("   2. Assurez-vous que SQL Server est en cours d'exécution");
        Console.WriteLine("   3. Vérifiez les migrations en exécutant: dotnet ef database update");
        Console.WriteLine("   4. Vérifiez les logs d'erreur pour plus de détails");
    }
}

Console.WriteLine("\n Démarrage de l'application...");
app.Run();