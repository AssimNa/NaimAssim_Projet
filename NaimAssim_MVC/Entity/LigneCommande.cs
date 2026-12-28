using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.Entity;

// Table de liaison : Commande N-N Produit
public class LigneCommande
{
    public int Id { get; set; }

    public int CommandeId { get; set; }
    public Commande? Commande { get; set; }

    [Display(Name = "Produit")]
    public int ProduitId { get; set; }
    public Produit? Produit { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1.")]
    [Display(Name = "Quantité")]
    public int Quantite { get; set; }

    // Prix au moment de la commande (le prix du produit peut changer après)
    [Display(Name = "Prix unitaire")]
    public decimal PrixUnitaire { get; set; }
}
