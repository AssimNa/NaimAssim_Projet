using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;
using NaimAssim_MVC.Services;

namespace NaimAssim_MVC.Controllers;

public class CommandesController : Controller
{
    private readonly AppDbContext _context;
    private readonly ICommandeService _commandes;

    public CommandesController(AppDbContext context, ICommandeService commandes)
    {
        _context = context;
        _commandes = commandes;
    }

    public async Task<IActionResult> Index()
    {
        var commandes = await _context.Commandes
            .Include(c => c.Client)
            .Include(c => c.Utilisateur)
            .Include(c => c.LignesCommande)
            .AsNoTracking()
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync();
        return View(commandes);
    }

    // Étape 1 : choisir le client
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await ChargerClientsAsync();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([Bind("ClientId")] Commande commande)
    {
        if (!await _context.Clients.AnyAsync(c => c.Id == commande.ClientId))
            ModelState.AddModelError("ClientId", "Choisissez un client.");

        if (!ModelState.IsValid)
        {
            await ChargerClientsAsync();
            return View(commande);
        }

        commande.DateCommande = DateTime.Now;
        commande.UtilisateurId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        _context.Commandes.Add(commande);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = commande.Id });
    }

    // Étape 2 : ajouter les produits
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var commande = await TrouverAsync(id);
        if (commande == null) return NotFound();

        ViewBag.Produits = await _context.Produits
            .Where(p => p.QuantiteStock > 0)
            .OrderBy(p => p.Nom)
            .Select(p => new SelectListItem($"{p.Nom} (stock : {p.QuantiteStock})", p.Id.ToString()))
            .ToListAsync();
        return View(commande);
    }

    // Facture à imprimer
    [HttpGet]
    public async Task<IActionResult> Facture(int id)
    {
        var commande = await TrouverAsync(id);
        if (commande == null) return NotFound();

        if (commande.LignesCommande.Count == 0)
        {
            TempData["Erreur"] = "Ajoutez un produit avant d'afficher la facture.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(commande);
    }

    [HttpPost]
    public async Task<IActionResult> AjouterLigne(int id, int produitId, int quantite)
    {
        TempData["Erreur"] = await _commandes.AjouterLigneAsync(id, produitId, quantite);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> SupprimerLigne(int id, int ligneId)
    {
        TempData["Erreur"] = await _commandes.SupprimerLigneAsync(id, ligneId);
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var erreur = await _commandes.SupprimerCommandeAsync(id);
        if (erreur == null) TempData["Succes"] = "Commande supprimée, stock remis à jour.";
        else TempData["Erreur"] = erreur;
        return RedirectToAction(nameof(Index));
    }

    // La commande avec son client, son utilisateur et ses produits
    private Task<Commande?> TrouverAsync(int id) =>
        _context.Commandes
            .Include(c => c.Client)
            .Include(c => c.Utilisateur)
            .Include(c => c.LignesCommande).ThenInclude(l => l.Produit)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

    private async Task ChargerClientsAsync() =>
        ViewBag.Clients = new SelectList(await _context.Clients.OrderBy(c => c.Nom).ToListAsync(), "Id", "Nom");
}
