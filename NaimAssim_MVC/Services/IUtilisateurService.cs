using NaimAssim_MVC.Entity;

namespace NaimAssim_MVC.Services;

public interface IUtilisateurService
{
    Task<bool> ExisteAsync();
    Task<Utilisateur?> VerifierConnexionAsync(string email, string motDePasse);
    Task<List<Utilisateur>> ListeAsync();
    Task<Utilisateur?> TrouverAsync(int id);
    Task<List<Role>> RolesAsync();

    // Ces méthodes retournent un message d'erreur, ou null si tout va bien
    Task<string?> CreerAsync(string nomComplet, string email, string motDePasse, int roleId);
    Task<string?> ChangerRoleAsync(int id, int roleId);
    Task<string?> ChangerMotDePasseAsync(int id, string actuel, string nouveau);
    Task<string?> SupprimerAsync(int id);
}
