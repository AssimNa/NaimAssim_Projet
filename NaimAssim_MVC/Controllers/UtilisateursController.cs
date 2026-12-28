using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NaimAssim_MVC.Services;
using NaimAssim_MVC.ViewModels;

namespace NaimAssim_MVC.Controllers;

// Gestion des comptes et des rôles : Admin seulement
[Authorize(Roles = "Admin")]
public class UtilisateursController : Controller
{
    private readonly IUtilisateurService _utilisateurs;

    public UtilisateursController(IUtilisateurService utilisateurs)
    {
        _utilisateurs = utilisateurs;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Roles = await _utilisateurs.RolesAsync();
        return View(await _utilisateurs.ListeAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await ChargerRolesAsync();
        return View(new CompteViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(CompteViewModel model)
    {
        if (ModelState.IsValid)
        {
            var erreur = await _utilisateurs.CreerAsync(model.NomComplet, model.Email, model.MotDePasse, model.RoleId);
            if (erreur == null)
            {
                TempData["Succes"] = "Utilisateur ajouté.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", erreur);
        }

        await ChargerRolesAsync();
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ChangerRole(int id, int roleId)
    {
        // L'admin ne touche pas à son propre compte : il reste toujours un admin
        var erreur = EstMoi(id)
            ? "Vous ne pouvez pas changer votre propre rôle."
            : await _utilisateurs.ChangerRoleAsync(id, roleId);
        return Terminer(erreur, "Rôle modifié.");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var erreur = EstMoi(id)
            ? "Vous ne pouvez pas supprimer votre propre compte."
            : await _utilisateurs.SupprimerAsync(id);
        return Terminer(erreur, "Utilisateur supprimé.");
    }

    private bool EstMoi(int id) => User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();

    private IActionResult Terminer(string? erreur, string succes)
    {
        if (erreur == null) TempData["Succes"] = succes;
        else TempData["Erreur"] = erreur;
        return RedirectToAction(nameof(Index));
    }

    private async Task ChargerRolesAsync() =>
        ViewBag.Roles = new SelectList(await _utilisateurs.RolesAsync(), "Id", "Nom");
}
