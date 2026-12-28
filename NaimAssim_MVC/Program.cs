using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Toutes les pages demandent une connexion, sauf [AllowAnonymous]
    options.Filters.Add(new AuthorizeFilter());
    // Protection CSRF sur tous les formulaires POST
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Connexion à SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();
builder.Services.AddScoped<ICommandeService, CommandeService>();

// Connexion par cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccesRefuse";

        // Compte supprimé ou rôle changé : l'utilisateur doit se reconnecter
        options.Events.OnValidatePrincipal = async context =>
        {
            var service = context.HttpContext.RequestServices.GetRequiredService<IUtilisateurService>();
            int.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
            var utilisateur = await service.TrouverAsync(id);

            if (utilisateur == null || !context.Principal!.IsInRole(utilisateur.Role!.Nom))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync();
            }
        };
    });

var app = builder.Build();

// Au démarrage : créer la base si besoin et ajouter les données d'exemple
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DonneesExemple.Ajouter(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
// Dates et prix au format français
app.UseRequestLocalization("fr-FR");
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
