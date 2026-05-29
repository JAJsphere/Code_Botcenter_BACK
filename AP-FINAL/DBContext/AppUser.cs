using Microsoft.AspNetCore.Identity;

public class AppUser : IdentityUser
{
    public string? Nom {  get; set; }

    public string? Prenom { get; set; }

    public int? IdZone { get; set; }

}