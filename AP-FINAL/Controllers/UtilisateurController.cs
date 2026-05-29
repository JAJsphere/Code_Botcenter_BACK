using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RepositoryPOO;
using AP_FINAL.DBContext;


namespace AP_FINAL.Controllers
{

    [ApiController]
    [Route("Utilisateur")]
    public class UtilisateurController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<AppUser> _userManager;
        public UtilisateurController(IConfiguration configuration, UserManager<AppUser> userManager)
        {
            _configuration = configuration;
            _userManager = userManager;

        }

        /// <summary>
        /// Renvoie tous les objets avec les paramètres 
        /// </summary>
        /// <returns></returns>
        [Route("Search")]
        [HttpGet]
        [Authorize]
        public IEnumerable<Utilisateur> GetAllUtilisateurs([FromQuery] Utilisateur b)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            List<Utilisateur> Utilisateurs = repo.GetByPredicate(b).Cast<Utilisateur>().ToList();
            return Utilisateurs;
        }

        [Route("Single")]
        [HttpGet]
        [Authorize]
        public Utilisateur GetUtilisateurById(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            Utilisateur Utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { Id = id });

            return Utilisateur;
        }

        [Route("Add")]
        [HttpPut]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public ActionResult<Utilisateur> Insert(Utilisateur Utilisateur)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            int id = repo.SaveObject(Utilisateur);
            if (id > 0)
            {
                return Ok(Utilisateur);
            }
            else
            {
                return StatusCode(500);
            }
        }


        [Route("Update")]
        [HttpPost]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public async Task<ActionResult> Update([FromBody] DTOUtilisateursUpdate model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Vérifier que l'idUser est bien renseigné
            if (string.IsNullOrEmpty(model.idUser))
                return StatusCode(400);

            // Récupérer l'utilisateur existant dans la table Utilisateur via son IDUSER
            Utilisateur utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { IdUser = model.idUser });
            if (utilisateur == null)
                return NotFound();

            // Mapper les champs de la table Utilisateur
            utilisateur.Nom = model.Nom;
            utilisateur.Prenom = model.Prenom;
            utilisateur.IdZone = model.Zone;
            repo.SaveObject(utilisateur); // Sauvegarder dans la table Utilisateur

            // Récupérer le compte Identity lié via le GUID (AspNetUsers.Id = Utilisateur.IDUSER)
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == utilisateur.IdUser);
            Console.WriteLine("IdUser : " + utilisateur.IdUser);
            Console.WriteLine("appUser : " + appUser);

            if (appUser != null)
            {
                // Mapper les champs -> Login
                appUser.Email = model.Login;
                appUser.UserName = model.Login;

                // Synchroniser Nom, Prenom, IdZone dans AspNetUsers aussi
                appUser.Nom = model.Nom;
                appUser.Prenom = model.Prenom;
                appUser.IdZone = model.Zone;

                await _userManager.UpdateAsync(appUser); // Sauvegarder dans AspNetUsers

                // Mettre à jour le rôle (un user Identity peut avoir plusieurs rôles)
                var currentRoles = await _userManager.GetRolesAsync(appUser);
                await _userManager.RemoveFromRolesAsync(appUser, currentRoles); // Supprimer tous les rôles actuels
                await _userManager.AddToRoleAsync(appUser, model.Role); // Ajouter le nouveau rôle
            }

            return Ok();
        }




        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")]
        public async Task<ActionResult> Delete(string idUser)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Vérifier que l'id reçu est valide
            if (string.IsNullOrEmpty(idUser))
                return StatusCode(400);

            // Vérifier que l'utilisateur existe
            Utilisateur utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { IdUser = idUser });
            if (utilisateur == null)
                return NotFound();

            // Vérifier si des robots sont encore assignés à cet utilisateur
            List<IBDDConnector> robots = repo.GetByPredicate(new Robot() { IdUtilisateur = utilisateur.Id });
            if (robots.Count > 0)
                return BadRequest(new { title = "Vous ne pouvez pas supprimer un utilisateur qui a encore des robots assignés." });

        
            // Supprimer dans la table Utilisateur
            bool res = repo.DeleteObject(utilisateur);
            if (!res)
                return StatusCode(500);

            // Supprimer dans AspNetUsers
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == idUser);
            if (appUser != null)
                await _userManager.DeleteAsync(appUser);

            return Ok();
        }



        // Méthode pour get les utilisateurs + filtres si y'en a
        [HttpGet("GetFilteredUtilisateurs")]
        public async Task<IEnumerable<DTOUtilisateursGet>> GetFilteredUtilisateurs([FromQuery] DTOUtilisateursGetFiltre filter)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un prédicat vide pour la recherche
            Utilisateur predicate = new Utilisateur();


            // Appliquer les filtres uniquement s'ils sont renseignés
            if (!string.IsNullOrEmpty(filter.Prenom)) predicate.Prenom = filter.Prenom;
            if (!string.IsNullOrEmpty(filter.Nom)) predicate.Nom = filter.Nom;
            if (filter.Zone != null)
            {
                // Chercher la zone par son nom pour récupérer son ID
                Zone z = repo.GetByPredicate(new Zone { Id = filter.Zone.Value }).Cast<Zone>().FirstOrDefault();
                if (z != null) predicate.IdZone = z.Id;
            }


            // Récupérer les utilisateurs depuis la BDD selon le prédicat
            List<Utilisateur> utilisateurs = repo.GetByPredicate(predicate).Cast<Utilisateur>().ToList();



            // Charger la Zone complète pour chaque utilisateur (clé étrangère)
            foreach (var utilisateur in utilisateurs)
            {
                if (utilisateur.Zone?.Id > 0)
                    utilisateur.Zone = (Zone)repo.GetObjectById(new Zone() { Id = utilisateur.Zone.Id });
            }


            var result = new List<DTOUtilisateursGet>();


            // Pour chaque utilisateur récupérés
            foreach (var utilisateur in utilisateurs)
            {
                // Chercher le compte Identity lié via IdUser
                var appUser = _userManager.Users.FirstOrDefault(u => u.Id == utilisateur.IdUser);

                string login = "Inconnu";
                string role = "Inconnu";

                if (appUser != null)
                {
                    // Récupérer le login depuis Identity
                    login = appUser.UserName ?? "Inconnu";
                    // Récupérer le premier rôle depuis Identity
                    var roles = await _userManager.GetRolesAsync(appUser);
                    role = roles.FirstOrDefault() ?? "Inconnu";

                }

                // Construire le DTO avec les données des deux sources
                result.Add(new DTOUtilisateursGet
                {

                    Id = utilisateur.Id, // Id int (ma classe)
                    IdUser = utilisateur.IdUser, // Id string (aspnet GUID)
                    Prenom = utilisateur.Prenom ?? "Inconnu",
                    Nom = utilisateur.Nom ?? "Inconnu",
                    Zone = utilisateur.Zone.Id,
                    Login = login,
                    Role = role
                });
            }

            return result;
        }

    }
}
