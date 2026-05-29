using System.ComponentModel.DataAnnotations;

public class DTOZonesUpdate
{

    public required int IdZone {  get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public required string NomZone { get; set; }

}