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




        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")]
        public async Task<ActionResult> Delete(string idUser) // Reçoit le GUID d'un utilisateur (aspnet)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Je récupère l'utilisateur de ma table Utilisateur en cherchant par idUser, le GUID de aspnet
            Utilisateur utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { IdUser = idUser });

            // On vérifie si l'utilisateur existe
            if (utilisateur == null)
                return NotFound();



            // Vérifier si des robots sont encore assignés à cet utilisateur (car on ne peut pas supprimer un utilisateur si lié à un robot)
            
            // Je récupère tous les robots qui ont l'utilisateur passé en param assigné (avec l'id INT de ma classe, car robot est lié à cet id)
            List<IBDDConnector> robots = repo.GetByPredicate(new Robot() { IdUtilisateur = utilisateur.Id });
            // Si renvoie au moins une ligne -> Au moins un robot est lié à avec cet utilisateur -> Donc refuse suppression
            if (robots.Count > 0)
                return BadRequest(new { title = "Vous ne pouvez pas supprimer un utilisateur qui a encore des robots assignés." });

         
            bool res = repo.DeleteObject(utilisateur);  // Supprimer de la table Utilisateur en BDD

            // Si res = false -> Erreur
            if (!res)
                return StatusCode(500);


            // Supprimer de AspNetUsers en BDD
            // On cherche dans AspNetUsers le premier utilisateur dont l'ID correspond au idUser passé en param
            // (SELECT * FROM AspNetUsers WHERE Id = idUser)
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == idUser);  
            // Si on trouve l'utilisateur
            if (appUser != null)
                await _userManager.DeleteAsync(appUser); // On le supprime de la BDD

            return Ok();
        }



        // Méthode pour get les utilisateurs + filtres si y'en a
        [HttpGet("GetFilteredUtilisateurs")]
        public async Task<IEnumerable<DTOUtilisateursGet>> GetFilteredUtilisateurs([FromQuery] DTOUtilisateursGetFiltre filter) // Reçoit un DTOUtilisateurGetFiltre
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un prédicat vide pour la recherche
            Utilisateur predicate = new Utilisateur();

            // Appliquer les filtres uniquement s'ils sont renseignés

            // Si filtre par prénom demandé
            if (!string.IsNullOrEmpty(filter.Prenom)) 
                predicate.Prenom = filter.Prenom; // J'assigne à l'attribut Prenom de la classe Utilisateur, le prenom reçu par le front

            // Si filtre par nom demandé
            if (!string.IsNullOrEmpty(filter.Nom)) 
                predicate.Nom = filter.Nom;

            // Si filtre par zone demandé 
            if(filter.Zone != null)
{
                predicate.IdZone = filter.Zone.Value;
            }


            // Récupérer les utilisateurs depuis la BDD selon le filtre choisi
            List<Utilisateur> utilisateurs = repo.GetByPredicate(predicate).Cast<Utilisateur>().ToList();



            // Charger la Zone complète pour chaque utilisateur 
            foreach (var utilisateur in utilisateurs)
            {
                // Va chercher la zone complète en BDD par son ID et on remplace l'objet Zone qui n'avait que l'id, par l'objet zone complet avec toutes les infos
                if (utilisateur.Zone?.Id > 0) // Verifie si la zone existe avec ID valide (? -> rend à null et évite crash)
                    utilisateur.Zone = (Zone)repo.GetObjectById(new Zone() { Id = utilisateur.Zone.Id });
            }


            var result = new List<DTOUtilisateursGet>();


            // Pour chaque utilisateur récupéré (par la requête filtrée)
            foreach (var utilisateur in utilisateurs)
            {
                // Chercher le compte Identity lié via IdUser
                // On cherche dans AspNetUsers l'utilisateur dont l'Id (GUID) correspond à l'IdUser de la table Utilisateur
                var appUser = _userManager.Users.FirstOrDefault(u => u.Id == utilisateur.IdUser);

                string login = "Inconnu";
                string role = "Inconnu";

                // On vérifie qu'un compte identity correspond bien à cet utilisateur (utilisateur de la ta
                if (appUser != null)
                {
                    // Récupérer le login depuis Identity
                    login = appUser.UserName ?? "Inconnu"; // On assigne UserName de AppUser (contenant le login) à la variable

                    // Récupérer le premier rôle depuis Identity
                    var roles = await _userManager.GetRolesAsync(appUser); // Retourne une liste de tous les rôles de cet utilisateur 
                    role = roles.FirstOrDefault() ?? "Inconnu"; // On place le premier rôle retourné dans la variable 

                }

                // Construire le DTO avec les données des deux sources
                result.Add(new DTOUtilisateursGet
                {

                    Id = utilisateur.Id, // J'assigne à ma DTO la valeur de l'id INT de mon utilisateur récupéré en BDD
                    IdUser = utilisateur.IdUser,
                    Prenom = utilisateur.Prenom ?? "Inconnu",
                    Nom = utilisateur.Nom ?? "Inconnu",
                    Zone = utilisateur.Zone.Id,
                    Login = login, // Ma variable login créée et remplie avec Identity
                    Role = role // Ma variable de rôle créée et remplie avec Identity
                });
            }

            return result; 
        }

    }
}
