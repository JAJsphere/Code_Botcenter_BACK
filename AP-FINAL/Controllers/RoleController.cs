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




        // Renvoie tous les rôles (conversion en ma DTO pour les noms des champs plutôt que aspnetusers)
        [Route("Search")]
        [HttpGet]
        [Authorize]

        // On dit que la méthode renvoie une liste de DTORolesGet (notre DTO) au lieu de IdentityRole (l'objet d'Identity)
        public IEnumerable<DTORolesGet> GetAllRoles()
        {
            // _roleManager.Roles -> récupère tous les rôles en base (en gros : select * from aspnetroles)
            // .Select() -> pour chaque rôle, on crée un nouveau DTORolesGet
            return _roleManager.Roles.Select(r => new DTORolesGet
            {
                Id = r.Id,           // on prend le Id du rôle Identity et on le met dans Id du DTO
                Libelle = r.Name ?? string.Empty  // on prend le Name du rôle Identity et on le renomme Libelle
                                                  // ?? string.Empty -> si Name est null, on met une chaine vide à la place
            }).ToList(); // .ToList() -> convertit le résultat en liste
        }




        // Ajouter un rôle
        [Route("Add")]
        [HttpPut]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public async Task<ActionResult> Insert(string roleName)
        {
            IdentityResult result = await _roleManager.CreateAsync(new IdentityRole(roleName));
            if (result.Succeeded)
                return Ok(roleName);
            else
                return StatusCode(500);
        }





        // Supprimer un rôle
        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public async Task<ActionResult> Delete(string roleName)
        {
            IdentityRole role = await _roleManager.FindByNameAsync(roleName);
            if (role == null) return StatusCode(400);

            IdentityResult result = await _roleManager.DeleteAsync(role);
            if (result.Succeeded)
                return Ok(roleName);
            else
                return StatusCode(500);
        }
    }
}