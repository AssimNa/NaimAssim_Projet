using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Controllers;

[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? recherche)
    {
        var requete = _context.Categories.AsNoTracking();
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
    public async Task<IActionResult> Create([Bind("Nom,Description")] Categorie categorie)
    {
        if (!ModelState.IsValid) return View(categorie);

        _context.Categories.Add(categorie);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Catégorie ajoutée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var categorie = await _context.Categories.FindAsync(id);
        if (categorie == null) return NotFound();
        return View(categorie);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Nom,Description")] Categorie categorie)
    {
        if (!await _context.Categories.AnyAsync(x => x.Id == id)) return NotFound();

        if (!ModelState.IsValid) return View(categorie);

        categorie.Id = id;
        _context.Categories.Update(categorie);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Catégorie modifiée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var categorie = await _context.Categories.FindAsync(id);
        if (categorie == null) return NotFound();

        if (await _context.Produits.AnyAsync(p => p.CategorieId == id))
        {
            TempData["Erreur"] = "Impossible de supprimer : cette catégorie contient des produits.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(categorie);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Catégorie supprimée.";
        return RedirectToAction(nameof(Index));
    }
}
