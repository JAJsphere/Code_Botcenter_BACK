using Microsoft.AspNetCore.Identity;


// Création de ma propre classe pour étendre IdentityUser, pour y ajouter le nom, le prénom, et la zone d'un utilisateur
public class AppUser : IdentityUser // La table aspnetuser ne contient pas les champs que je souhaite
{
    public string? Nom {  get; set; }

    public string? Prenom { get; set; }

    public int? IdZone { get; set; }

}