using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NaimAssim_MVC.Data;
using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Services;

public class UtilisateurService : IUtilisateurService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Utilisateur> _hasher = new();

    public UtilisateurService(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExisteAsync() => _context.Utilisateurs.AnyAsync();

    public async Task<Utilisateur?> VerifierConnexionAsync(string email, string motDePasse)
    {
        email = email.Trim();
        var utilisateur = await _context.Utilisateurs
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (utilisateur == null) return null;

        // On compare le mot de passe avec le hash enregistré
        var resultat = _hasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, motDePasse);
        return resultat == PasswordVerificationResult.Failed ? null : utilisateur;
    }

    public Task<List<Utilisateur>> ListeAsync() =>
        _context.Utilisateurs.Include(u => u.Role).OrderBy(u => u.NomComplet).ToListAsync();

    public Task<Utilisateur?> TrouverAsync(int id) =>
        _context.Utilisateurs.Include(u => u.Role).AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public Task<List<Role>> RolesAsync() => _context.Roles.OrderBy(r => r.Nom).ToListAsync();

    public async Task<string?> CreerAsync(string nomComplet, string email, string motDePasse, int roleId)
    {
        email = email.Trim();

        if (await _context.Utilisateurs.AnyAsync(u => u.Email == email))
            return "Cet email est déjà utilisé.";

        if (!await _context.Roles.AnyAsync(r => r.Id == roleId))
            return "Rôle invalide.";

        var utilisateur = new Utilisateur { NomComplet = nomComplet.Trim(), Email = email, RoleId = roleId };
        utilisateur.MotDePasseHash = _hasher.HashPassword(utilisateur, motDePasse);

        _context.Utilisateurs.Add(utilisateur);
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> ChangerRoleAsync(int id, int roleId)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null) return "Utilisateur introuvable.";

        if (!await _context.Roles.AnyAsync(r => r.Id == roleId))
            return "Rôle invalide.";

        utilisateur.RoleId = roleId;
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> ChangerMotDePasseAsync(int id, string actuel, string nouveau)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null) return "Utilisateur introuvable.";

        // Il faut connaître l'ancien mot de passe pour le changer
        var resultat = _hasher.VerifyHashedPassword(utilisateur, utilisateur.MotDePasseHash, actuel);
        if (resultat == PasswordVerificationResult.Failed)
            return "Le mot de passe actuel est incorrect.";

        utilisateur.MotDePasseHash = _hasher.HashPassword(utilisateur, nouveau);
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string?> SupprimerAsync(int id)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(id);
        if (utilisateur == null) return "Utilisateur introuvable.";

        if (await _context.Commandes.AnyAsync(c => c.UtilisateurId == id))
            return "Impossible de supprimer : cet utilisateur a enregistré des commandes.";

        _context.Utilisateurs.Remove(utilisateur);
        await _context.SaveChangesAsync();
        return null;
    }
}
