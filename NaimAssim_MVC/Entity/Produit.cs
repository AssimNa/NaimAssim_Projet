using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.Entity;

public class Produit
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La référence est obligatoire.")]
    [StringLength(30)]
    [Display(Name = "Référence")]
    public string Reference { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(150)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prix est obligatoire.")]
    [Range(0.01, 1000000, ErrorMessage = "Le prix doit être supérieur à 0.")]
    [Display(Name = "Prix unitaire")]
    public decimal PrixUnitaire { get; set; }

    [Required(ErrorMessage = "La quantité est obligatoire.")]
    [Range(0, int.MaxValue, ErrorMessage = "La quantité ne peut pas être négative.")]
    [Display(Name = "Quantité en stock")]
    public int QuantiteStock { get; set; }

    // Clé étrangère vers Categorie
    [Required(ErrorMessage = "Choisissez une catégorie.")]
    [Display(Name = "Catégorie")]
    public int CategorieId { get; set; }
    public Categorie? Categorie { get; set; }

    // Clé étrangère vers Fournisseur
    [Required(ErrorMessage = "Choisissez un fournisseur.")]
    [Display(Name = "Fournisseur")]
    public int FournisseurId { get; set; }
    public Fournisseur? Fournisseur { get; set; }

    // Relation N-N avec Commande, via LigneCommande
    public ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
}
