using System.ComponentModel.DataAnnotations;

public class DTOFonctionsPost
{

    // Pour get les zones sans filtre

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public required string Libelle { get; set; }

}