using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NaimAssim_MVC.Services;
using NaimAssim_MVC.ViewModels;

namespace NaimAssim_MVC.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IUtilisateurService _utilisateurs;

    public AccountController(IUtilisateurService utilisateurs)
    {
        _utilisateurs = utilisateurs;
    }

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl)
    {
        // Base vide : on crée d'abord le premier admin
        if (!await _utilisateurs.ExisteAsync())
            return RedirectToAction(nameof(PremierAdmin));

        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var utilisateur = await _utilisateurs.VerifierConnexionAsync(model.Email, model.MotDePasse);
        if (utilisateur == null)
        {
            ModelState.AddModelError("", "Email ou mot de passe incorrect.");
            return View(model);
        }

        // Les informations gardées dans le cookie, dont le rôle
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new(ClaimTypes.Name, utilisateur.NomComplet),
            new(ClaimTypes.Role, utilisateur.Role!.Nom)
        };
        var identite = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identite));

        // On accepte seulement une adresse de notre site
        if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    // Accessible seulement quand la table Utilisateurs est vide
    [HttpGet]
    public async Task<IActionResult> PremierAdmin()
    {
        if (await _utilisateurs.ExisteAsync()) return RedirectToAction(nameof(Login));
        return View(new CompteViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> PremierAdmin(CompteViewModel model)
    {
        if (await _utilisateurs.ExisteAsync()) return RedirectToAction(nameof(Login));
        if (!ModelState.IsValid) return View(model);

        var roles = await _utilisateurs.RolesAsync();
        var admin = roles.First(r => r.Nom == "Admin");

        var erreur = await _utilisateurs.CreerAsync(model.NomComplet, model.Email, model.MotDePasse, admin.Id);
        if (erreur != null)
        {
            ModelState.AddModelError("", erreur);
            return View(model);
        }

        TempData["Succes"] = "Compte admin créé. Connectez-vous.";
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccesRefuse() => View();
}
