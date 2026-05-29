using System.ComponentModel.DataAnnotations;

public class DTOMaintenancesPatch
{

    // Ne s'utilise QUE quand on "Clôture" une maintenance, les deux seuls champs à remplir sont ceux-ci : 

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string? DescSolution { get; set; }

    [Required(ErrorMessage = "Le date est obligatoire.")]
    public DateTime DateFin { get; set; }
}