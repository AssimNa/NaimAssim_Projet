using System.ComponentModel.DataAnnotations;

namespace NaimAssim_MVC.ViewModels;

public class MotDePasseViewModel
{
    [Required(ErrorMessage = "Le mot de passe actuel est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe actuel")]
    public string Actuel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nouveau mot de passe")]
    public string Nouveau { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirmez le nouveau mot de passe.")]
    [Compare(nameof(Nouveau), ErrorMessage = "Les deux mots de passe sont différents.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmer le nouveau mot de passe")]
    public string Confirmation { get; set; } = string.Empty;
}
