using System.ComponentModel.DataAnnotations;

public class DTORobotGetFiltre
{

    // Les get pour les filtres
    public string? Nom { get; set; }          
    public string? NumeroSerie { get; set; }
    public string? Zone { get; set; } // Filtrer par Zone
    public string?  Fonction { get; set; } // Filtrer par fonctions
    public string?  Proprietaire { get; set; } // Filtrer par proprios (utilisateurs)
    public string? Etat { get; set; } // Filtrer par Etat 

}       