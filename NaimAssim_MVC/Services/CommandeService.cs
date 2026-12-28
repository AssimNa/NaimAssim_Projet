using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Services;

// Règle : le stock diminue quand on ajoute une ligne, et revient quand on la supprime
public class CommandeService : ICommandeService
{
    private readonly AppDbContext _context;

    public CommandeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<string?> AjouterLigneAsync(int commandeId, int produitId, int quantite)
    {
        if (quantite < 1) return "La quantité doit être au moins 1.";

        var commande = await _context.Commandes
            .Include(c => c.LignesCommande)
            .FirstOrDefaultAsync(c => c.Id == commandeId);
        if (commande == null) return "Commande introuvable.";

        var produit = await _context.Produits.FindAsync(produitId);
        if (produit == null) return "Choisissez un produit.";

        if (produit.QuantiteStock < quantite)
            return $"Stock insuffisant : il reste {produit.QuantiteStock} unité(s) de {produit.Nom}.";

        // Produit déjà dans la commande : on augmente la quantité
        var ligne = commande.LignesCommande.FirstOrDefault(l => l.ProduitId == produitId);
        if (ligne != null)
        {
            ligne.Quantite += quantite;
        }
        else
        {
            commande.LignesCommande.Add(new LigneCommande
            {
                ProduitId = produitId,
                Quantite = quantite,
                PrixUnitaire = produit.PrixUnitaire
            });
        }

        produit.QuantiteStock -= quantite;

        // La ligne et le stock sont enregistrés ensemble
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SupprimerLigneAsync(int commandeId, int ligneId)
    {
        var ligne = await _context.LignesCommande
            .Include(l => l.Produit)
            .FirstOrDefaultAsync(l => l.Id == ligneId && l.CommandeId == commandeId);
        if (ligne == null) return "Ligne introuvable.";

        ligne.Produit!.QuantiteStock += ligne.Quantite;
        _context.LignesCommande.Remove(ligne);
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SupprimerCommandeAsync(int commandeId)
    {
        var commande = await _context.Commandes
            .Include(c => c.LignesCommande).ThenInclude(l => l.Produit)
            .FirstOrDefaultAsync(c => c.Id == commandeId);
        if (commande == null) return "Commande introuvable.";

        foreach (var ligne in commande.LignesCommande)
            ligne.Produit!.QuantiteStock += ligne.Quantite;

        _context.Commandes.Remove(commande);
        await _context.SaveChangesAsync();
        return null;
    }
}
