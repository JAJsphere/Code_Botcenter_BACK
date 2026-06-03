using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AP_FINAL.Controllers
{
    [ApiController]
    [Route("Role")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }



        // Renvoit tous les rôles 
        // Problème : Identity a ses propres noms de champs (name pour le nom du rôle, et des champs en plus inutiles)
        // Mais moi je veux renvoyer que l'id et le libelle, car c'est comme ça qu'est faite ma DTORolesGet
        // Je dois donc transformer l'objet Identity en ma DTO
        [Route("Search")]
        [HttpGet]
        [Authorize]

        public IEnumerable<DTORolesGet> GetAllRoles() // Renvoit une collection de DTORolesGet
        {
            // _roleManager.Roles -> Récupère tous les rôles en base de aspnetusersroles (select * from aspnetusersroles)
            // Une ligne de rôles dans aspnetuserroles contient : id, name, normalizedName... etc etc -> C'est trop

            // .Select() -> Pour chaque rôle, on ne garde que ce qu'il nous intéresse (id, name) et créer nouvel objet DTO avec seulement ces champs
            return _roleManager.Roles.Select(r => new DTORolesGet
            {

                // Correspondance des champs entre l'objet Identity et ma DTORolesGet
                Id = r.Id,     // Je prends le champ Id de mon DTO, et je lui donne la valeur que contient ce champ dans aspnetusersroles
                Libelle = r.Name ?? string.Empty // Je prends le libelle de mon DTO, et je lui donne la valeur que contient ce champ dans aspnetusersroles

            }).ToList(); // Convertit le résultat en liste 
        }

    }
}