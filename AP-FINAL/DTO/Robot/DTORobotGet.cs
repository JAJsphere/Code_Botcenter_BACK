public class DTORobotGet
{

    // Pour get les robots sans filtre
    public required int IdRobot {  get; set; }
    public required string Nom { get; set; }
    public required string NumeroSerie { get; set; }
    public required string Fonction { get; set; }  // Je prends que le nom de la fonction et pas tout l'objet
    public required string Etat { get; set; }      // pareil
    public required string Zone { get; set; }     // pareil
    public required string NomProprietaire { get; set; } // Nom de l'utilisateur 
    public required string PrenomProprietaire { get; set; } // Prenom


    // Les ID pour pré-remplir les champs dans mon form angular pour le update d'un robot
    public required int idEtat { get; set; }
    public required int idZone { get; set; }
    public required int idProprietaire { get; set; }
    public required int idFonction { get; set; }
}