using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Controllers;

public class ProduitsController : Controller
{
    private readonly AppDbContext _context;

    public ProduitsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? recherche, int? categorieId)
    {
        var requete = _context.Produits.Include(p => p.Categorie).Include(p => p.Fournisseur).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(recherche))
            requete = requete.Where(x => x.Nom.Contains(recherche) || x.Reference.Contains(recherche));

        // Si une catégorie est choisie, on garde seulement ses produits
        if (categorieId != null)
            requete = requete.Where(x => x.CategorieId == categorieId);

        ViewData["Recherche"] = recherche;
        ViewData["Filtre"] = !string.IsNullOrWhiteSpace(recherche) || categorieId != null;

        // Liste déroulante, avec la catégorie choisie déjà sélectionnée
        ViewBag.Categories = new SelectList(
            await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom", categorieId);

        return View(await requete.OrderBy(x => x.Nom).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await ChargerListesAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("Reference,Nom,PrixUnitaire,QuantiteStock,CategorieId,FournisseurId")] Produit produit)
    {
        if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference && p.Id != 0))
            ModelState.AddModelError("Reference", "Cette référence existe déjà.");

        if (!ModelState.IsValid)
        {
            await ChargerListesAsync();
            return View(produit);
        }

        _context.Produits.Add(produit);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Produit ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();
        await ChargerListesAsync();
        return View(produit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Reference,Nom,PrixUnitaire,QuantiteStock,CategorieId,FournisseurId")] Produit produit)
    {
        if (!await _context.Produits.AnyAsync(x => x.Id == id)) return NotFound();

        if (await _context.Produits.AnyAsync(p => p.Reference == produit.Reference && p.Id != id))
            ModelState.AddModelError("Reference", "Cette référence existe déjà.");

        if (!ModelState.IsValid)
        {
            await ChargerListesAsync();
            return View(produit);
        }

        produit.Id = id;
        _context.Produits.Update(produit);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Produit modifié.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var produit = await _context.Produits.FindAsync(id);
        if (produit == null) return NotFound();

        if (await _context.LignesCommande.AnyAsync(l => l.ProduitId == id))
        {
            TempData["Erreur"] = "Impossible de supprimer : ce produit est dans des commandes.";
            return RedirectToAction(nameof(Index));
        }

        _context.Produits.Remove(produit);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Produit supprimé.";
        return RedirectToAction(nameof(Index));
    }

    // Listes déroulantes du formulaire
    private async Task ChargerListesAsync()
    {
        ViewBag.Categories = new SelectList(await _context.Categories.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom");
        ViewBag.Fournisseurs = new SelectList(await _context.Fournisseurs.OrderBy(f => f.Nom).ToListAsync(), "Id", "Nom");
    }
}
