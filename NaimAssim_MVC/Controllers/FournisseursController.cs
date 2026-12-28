using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Controllers;

[Authorize(Roles = "Admin")]
public class FournisseursController : Controller
{
    private readonly AppDbContext _context;

    public FournisseursController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? recherche)
    {
        var requete = _context.Fournisseurs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(recherche))
            requete = requete.Where(x => x.Nom.Contains(recherche));

        ViewData["Recherche"] = recherche;
        return View(await requete.OrderBy(x => x.Nom).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Nom,Email,Telephone,Adresse")] Fournisseur fournisseur)
    {
        if (!ModelState.IsValid) return View(fournisseur);

        _context.Fournisseurs.Add(fournisseur);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Fournisseur ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var fournisseur = await _context.Fournisseurs.FindAsync(id);
        if (fournisseur == null) return NotFound();
        return View(fournisseur);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Nom,Email,Telephone,Adresse")] Fournisseur fournisseur)
    {
        if (!await _context.Fournisseurs.AnyAsync(x => x.Id == id)) return NotFound();

        if (!ModelState.IsValid) return View(fournisseur);

        fournisseur.Id = id;
        _context.Fournisseurs.Update(fournisseur);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Fournisseur modifié.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var fournisseur = await _context.Fournisseurs.FindAsync(id);
        if (fournisseur == null) return NotFound();

        if (await _context.Produits.AnyAsync(p => p.FournisseurId == id))
        {
            TempData["Erreur"] = "Impossible de supprimer : ce fournisseur a des produits.";
            return RedirectToAction(nameof(Index));
        }

        _context.Fournisseurs.Remove(fournisseur);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Fournisseur supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
