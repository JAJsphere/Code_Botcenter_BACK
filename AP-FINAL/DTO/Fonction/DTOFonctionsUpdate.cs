using System.ComponentModel.DataAnnotations;

public class DTOFonctionsUpdate
{

    // Pour get les zones sans filtre

    public required int IdFonction { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public required string Libelle { get; set; }

}