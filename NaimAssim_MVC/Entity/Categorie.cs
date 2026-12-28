using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.Entity;

// Categorie 1-N Produit
public class Categorie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public ICollection<Produit> Produits { get; set; } = new List<Produit>();
}
