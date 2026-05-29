using System.ComponentModel.DataAnnotations;

public class DTOUtilisateursUpdate
{
    [Required]
    public required string idUser { get; set; } // ID de aspnet

    [Required]
    public required string Prenom { get; set; }

    [Required]
    public required string Nom { get; set; }

    [Required]
    public required int Zone { get; set; } // Id de la zone

    [Required]
    public required string Login { get; set; }

    [Required]
    public required string Role { get; set; }  // id role


}
        