using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Controllers;

public class ClientsController : Controller
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? recherche)
    {
        var requete = _context.Clients.AsNoTracking();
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
    public async Task<IActionResult> Create([Bind("Nom,Email,Telephone,Adresse")] Client client)
    {
        if (!ModelState.IsValid) return View(client);

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Client ajouté.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound();
        return View(client);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, [Bind("Nom,Email,Telephone,Adresse")] Client client)
    {
        if (!await _context.Clients.AnyAsync(x => x.Id == id)) return NotFound();

        if (!ModelState.IsValid) return View(client);

        client.Id = id;
        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Client modifié.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return NotFound();

        if (await _context.Commandes.AnyAsync(c => c.ClientId == id))
        {
            TempData["Erreur"] = "Impossible de supprimer : ce client a des commandes.";
            return RedirectToAction(nameof(Index));
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        TempData["Succes"] = "Client supprimé.";
        return RedirectToAction(nameof(Index));
    }
}
