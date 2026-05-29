using System.ComponentModel.DataAnnotations;

public class DTOZonesPost
{

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public required string NomZone { get; set; }

}