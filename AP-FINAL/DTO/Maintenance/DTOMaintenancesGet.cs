using Data;

public class DTOMaintenancesGet
{

    // Pour get les maintenances sans filtre
    public required int Id { get ; set; }
    public required string DescPanne { get; set; }
    public required DateTime DateDebut { get; set; }
    public string? DescSolution { get; set; }
    public DateTime? DateFin { get; set; }
    public required string NomUtilisateur { get; set; } // Le nom de l'utilisateur qui a mis le robot en maintenance
    public required string PrenomUtilisateur { get; set; } 
    public required string Robot { get; set; } // Le nom du robot
    public required int idRobot { get; set; } // Id du robot

    public required int idUtilisateur { get; set;  } // Id de l'utilisateur 

}

    