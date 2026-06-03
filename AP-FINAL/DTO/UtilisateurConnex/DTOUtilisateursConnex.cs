using System.Data;

public class DTOUtilisateursConnex
{


    public required string IdUser { get; set; } 
    public required string Email { get; set; }
    public required string Pseudo { get; set; }
    public IList<string> Roles { get; set; } = new List<string>(); // Ilist -> une liste de string, car liste de rôles

}
