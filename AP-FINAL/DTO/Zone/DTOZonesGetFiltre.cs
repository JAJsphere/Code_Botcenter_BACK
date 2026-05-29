using System.ComponentModel.DataAnnotations;

public class DTOZonesGetFiltre
{

    // Les get pour les filtres -> Je ne filtre que par le nom de la zone

    public int? Id { get; set; }
    public string? NomZone { get; set; }


}