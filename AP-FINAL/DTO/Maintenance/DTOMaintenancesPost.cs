using System.ComponentModel.DataAnnotations;

public class DTOMaintenancesPost
{

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string? DescPanne { get; set; }

    [Required(ErrorMessage = "Le date est obligatoire.")]
    public DateTime DateDebut { get; set; }

    [Required(ErrorMessage = "Le nom du robot est obligatoire.")]
    public int IdRobot { get; set; }

    [Required(ErrorMessage = "Le technicien est obligatoire.")]
    public int IdUtilisateur { get; set; }
}