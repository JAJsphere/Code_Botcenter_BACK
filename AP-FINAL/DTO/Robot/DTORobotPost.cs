
using System.ComponentModel.DataAnnotations;

public class DTORobotPost
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Nom { get; set; } = string.Empty;


    [Required(ErrorMessage = "Le numéro de série est obligatoire.")]
    public string NumeroSerie { get; set; } = string.Empty;


    /* Range 1 -> Pour éviter que .NET pense que la valeur de fonction n'est pas vide
        (côté angular j'ai mis 0 par défaut pour "non sélectionné" et c'est compté comme valeur valide), 
        donc on force de commencer à 1 pour être valide */

    [Range(1, int.MaxValue, ErrorMessage = "La fonction est obligatoire.")]
    public int Fonction { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "L'état est obligatoire.")]
    public int Etat { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "La zone est obligatoire.")]
    public int Zone { get; set; }


    [Range(1, int.MaxValue, ErrorMessage = "Le propriétaire est obligatoire.")]
    public int Proprietaire { get; set; }
}