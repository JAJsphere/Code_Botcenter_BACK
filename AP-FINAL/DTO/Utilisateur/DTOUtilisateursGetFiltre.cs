using System.ComponentModel.DataAnnotations;

public class DTOUtilisateursGetFiltre
{

    // Les get pour les filtres -> Je ne filtre que par le nom de la zone

    public string? Prenom { get; set; }
    public string? Nom { get; set; }
    public int? Zone { get; set; } // Le nom de la zone 
    public string? Role { get; set; } = "Inconnu";

    // Il me faudra le login et le rôle aussi

}

