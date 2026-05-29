using System.ComponentModel.DataAnnotations;

public class DTORobotUpdate
{
    [Required]
    public int Id { get; set; }        // ID du robot à modifier

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le numéro de série est obligatoire.")]
    public string NumeroSerie { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fonction est obligatoire.")]
    public int Fonction { get; set; }  // idFonction

    [Required(ErrorMessage = "L'état est obligatoire.")]
    public int Etat { get; set; }      // idEtat

    [Required(ErrorMessage = "La zone est obligatoire.")]
    public int Zone { get; set; }      // idZone

    [Required(ErrorMessage = "Le propriétaire est obligatoire.")]
    public int Proprietaire { get; set; } // idUtilisateur
}