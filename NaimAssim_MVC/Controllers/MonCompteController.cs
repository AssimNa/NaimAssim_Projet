using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NaimAssim_MVC.Services;
using NaimAssim_MVC.ViewModels;

namespace NaimAssim_MVC.Controllers;

// Compte de l'utilisateur connecté, Admin ou Employé
public class MonCompteController : Controller
{
    private readonly IUtilisateurService _utilisateurs;

    public MonCompteController(IUtilisateurService utilisateurs)
    {
        _utilisateurs = utilisateurs;
    }

    [HttpGet]
    public IActionResult MotDePasse() => View(new MotDePasseViewModel());

    [HttpPost]
    public async Task<IActionResult> MotDePasse(MotDePasseViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // L'id vient du cookie, pas du formulaire : chacun change seulement son mot de passe
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var erreur = await _utilisateurs.ChangerMotDePasseAsync(id, model.Actuel, model.Nouveau);
        if (erreur != null)
        {
            ModelState.AddModelError(nameof(model.Actuel), erreur);
            return View(model);
        }

        TempData["Succes"] = "Mot de passe changé.";
        return RedirectToAction("Index", "Home");
    }
}
