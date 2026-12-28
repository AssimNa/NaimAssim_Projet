using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.ViewModels;

// Formulaire de création d'un compte
public class CompteViewModel
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(100, ErrorMessage = "100 caractères maximum.")]
    [Display(Name = "Nom complet")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Email invalide.")]
    [StringLength(150, ErrorMessage = "150 caractères maximum.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string MotDePasse { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirmez le mot de passe.")]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les deux mots de passe sont différents.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmer le mot de passe")]
    public string Confirmation { get; set; } = string.Empty;

    [Display(Name = "Rôle")]
    public int RoleId { get; set; }
}
