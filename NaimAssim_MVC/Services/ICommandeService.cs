namespace NaimAssim_MVC.Services;

// Chaque méthode retourne un message d'erreur, ou null si tout va bien
public interface ICommandeService
{
    Task<string?> AjouterLigneAsync(int commandeId, int produitId, int quantite);
    Task<string?> SupprimerLigneAsync(int commandeId, int ligneId);
    Task<string?> SupprimerCommandeAsync(int commandeId);
}
