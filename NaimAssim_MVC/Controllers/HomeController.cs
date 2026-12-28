using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Models;
using NaimAssim_MVC.ViewModels;

namespace NaimAssim_MVC.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // Tableau de bord
    public async Task<IActionResult> Index()
    {
        var model = new DashboardViewModel
        {
            NombreProduits = await _context.Produits.CountAsync(),
            NombreClients = await _context.Clients.CountAsync(),
            NombreCommandes = await _context.Commandes.CountAsync(),
            ChiffreAffaires = await _context.LignesCommande.SumAsync(l => l.Quantite * l.PrixUnitaire),
            StockFaible = await _context.Produits
                .Where(p => p.QuantiteStock <= 5)
                .OrderBy(p => p.QuantiteStock).Take(5).ToListAsync(),
            DernieresCommandes = await _context.Commandes
                .Include(c => c.Client).Include(c => c.LignesCommande)
                .OrderByDescending(c => c.DateCommande).Take(5).ToListAsync()
        };
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
