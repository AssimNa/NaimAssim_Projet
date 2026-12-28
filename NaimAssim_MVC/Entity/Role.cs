using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.Entity;

// Role 1-N Utilisateur
public class Role
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du rôle est obligatoire.")]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    public ICollection<Utilisateur> Utilisateurs { get; set; } = new List<Utilisateur>();
}
