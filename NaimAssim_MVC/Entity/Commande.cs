using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NaimAssim_MVC.Entity;

public class Commande
{
    public int Id { get; set; }

    [Display(Name = "Date de commande")]
    public DateTime DateCommande { get; set; } = DateTime.Now;

    // Clé étrangère vers Client
    [Required(ErrorMessage = "Choisissez un client.")]
    [Display(Name = "Client")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    // L'utilisateur qui a enregistré la commande
    [Display(Name = "Utilisateur")]
    public int UtilisateurId { get; set; }
    public Utilisateur? Utilisateur { get; set; }

    // Relation N-N avec Produit, via LigneCommande
    public ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();

    // Calculé à partir des lignes, pas enregistré dans la base
    [NotMapped]
    public decimal Total => LignesCommande.Sum(l => l.Quantite * l.PrixUnitaire);
}
