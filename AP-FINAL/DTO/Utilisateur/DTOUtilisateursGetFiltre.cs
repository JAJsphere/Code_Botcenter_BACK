using System.ComponentModel.DataAnnotations;

public class DTOUtilisateursGetFiltre
{

    public string? Prenom { get; set; }
    public string? Nom { get; set; }
    public int? Zone { get; set; } 
    public string? Role { get; set; } = "Inconnu";

  

}

