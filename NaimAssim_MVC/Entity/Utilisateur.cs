using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.Entity;

public class Utilisateur
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom complet")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    // On stocke le hash, jamais le mot de passe en clair
    [Required]
    [StringLength(255)]
    public string MotDePasseHash { get; set; } = string.Empty;

    // Clé étrangère vers Role
    [Display(Name = "Rôle")]
    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
}
