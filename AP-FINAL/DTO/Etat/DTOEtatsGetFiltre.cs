using System.ComponentModel.DataAnnotations;

public class DTOEtatsGetFiltre
{

    // Les get pour les filtres 

    public int idEtat {  get; set; }
    public string? Libelle { get; set; } // Le nom de l'état


}