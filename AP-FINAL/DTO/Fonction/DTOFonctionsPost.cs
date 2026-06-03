using System.ComponentModel.DataAnnotations;

public class DTOFonctionsPost
{


    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public required string Libelle { get; set; }

}