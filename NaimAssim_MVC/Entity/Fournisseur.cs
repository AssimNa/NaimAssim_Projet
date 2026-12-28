using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.Entity;

// Fournisseur 1-N Produit
public class Fournisseur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email invalide.")]
    [StringLength(150)]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Téléphone invalide.")]
    [StringLength(20)]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [StringLength(250)]
    public string? Adresse { get; set; }

    public ICollection<Produit> Produits { get; set; } = new List<Produit>();
}
