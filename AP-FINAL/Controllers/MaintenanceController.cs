using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RepositoryPOO;

namespace AP_FINAL.Controllers
{

    [ApiController]
    [Route("Maintenance")]
    public class MaintenanceController : Controller
    {
        private readonly IConfiguration _configuration;
        public MaintenanceController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Renvoie tous les objets avec les paramètres 
        /// </summary>
        /// <returns></returns>
        [Route("Search")]
        [HttpGet]
        [Authorize]
        public IEnumerable<Maintenance> GetAllMaintenances([FromQuery] Maintenance b)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            List<Maintenance> Maintenances = repo.GetByPredicate(b).Cast<Maintenance>().ToList();
            return Maintenances;
        }

        [Route("Single")]
        [HttpGet]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public Maintenance GetMaintenanceById(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            Maintenance Maintenance = (Maintenance)repo.GetObjectById(new Maintenance() { Id = id });

            return Maintenance;
        }



        [Route("Add")]
        [HttpPut]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult<Maintenance> Insert(DTOMaintenancesPost model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Vérification AVANT de créer la maintenance
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = model.IdRobot });
            Etat etatActif = repo.GetByPredicate(new Etat { Libelle = "Actif" })
                                 .Cast<Etat>().FirstOrDefault();

            if (robot.IdEtat != etatActif.Id)
                return StatusCode(400); // Robot pas Actif -> on refuse
                                       

            Maintenance maintenance = new Maintenance
            {
                DescPanne = model.DescPanne,
                DateDebut = model.DateDebut,
                IdRobot = model.IdRobot,
                IdUtilisateur = model.IdUtilisateur
            };

            int id = repo.SaveObject(maintenance);

            // Mettre le robot en Maintenance
            Etat etatMaintenance = repo.GetByPredicate(new Etat { Libelle = "Maintenance" })
                                       .Cast<Etat>().FirstOrDefault();
            robot.IdEtat = etatMaintenance.Id;
            repo.SaveObject(robot);

            return id > 0 ? Ok(maintenance) : StatusCode(500);
        }





        [Route("Update")]
        [HttpPost]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult<Maintenance> Update(DTOMaintenancesUpdate model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (model.Id <= 0) return StatusCode(400);

            Maintenance maintenance = new Maintenance
            {
                Id = model.Id,
                DescPanne = model.DescPanne,
                DateDebut = model.DateDebut,
                IdRobot = model.IdRobot,
                IdUtilisateur = model.IdUtilisateur,
   
            };

            int id = repo.SaveObject(maintenance);
            return id > 0 ? Ok(maintenance) : StatusCode(500);
        }

        [Route("Delete")] 
        [HttpDelete] 
        [Authorize] 
        public ActionResult Delete(int id) // Méthode qui supprime une maintenance selon son id
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));
            // Création du repository avec la chaîne de connexion à la base de données

            if (id <= 0) return StatusCode(400);
            // Vérifie que l'id est valide, sinon retourne une erreur 400 (requête invalide)

            // Récupération de la maintenance à supprimer
            Maintenance maintenance = (Maintenance)repo.GetObjectById(new Maintenance() { Id = id });
            // On récupère l'objet maintenance correspondant à l'id

            if (maintenance == null) return NotFound();
            // Si aucune maintenance n'est trouvée, on retourne une erreur 404

            // Initialisation du robot à null
            Robot robot = null;

            // Vérifie si la maintenance est liée à un robot
            if (maintenance.IdRobot.HasValue)
            {
                robot = (Robot)repo.GetObjectById(new Robot() { Id = maintenance.IdRobot.Value });
                // Récupération du robot associé à la maintenance
            }

            // Suppression de la maintenance en base de données
            bool res = repo.DeleteObject(new Maintenance() { Id = id });
            // On supprime la maintenance en utilisant son id

            if (!res) return StatusCode(500);
            // Si la suppression échoue, on retourne une erreur serveur

            // Si un robot est associé à la maintenance
            if (robot != null)
            {
                // Récupération de l'état "Actif" dans la base de données
                Etat etatActif = repo.GetByPredicate(new Etat { Libelle = "Actif" })
                                     .Cast<Etat>() // Conversion des résultats en objets de type Etat
                                     .FirstOrDefault(); // On prend le premier résultat trouvé

                // Vérifie que l'état "Actif" existe
                if (etatActif != null)
                {
                    robot.IdEtat = etatActif.Id;
                    // On met à jour l'état du robot en "Actif"

                    repo.SaveObject(robot);
                    // Sauvegarde du robot avec son nouvel état en base de données
                }
            }

            return Ok();
            // Retourne une réponse HTTP 200 pour indiquer que la suppression a réussi
        }



        // Patch -> pour la clôturer
        [Route("Patch")]
        [HttpPatch]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult Patch(int id, DTOMaintenancesPatch model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (id <= 0) return StatusCode(400);

            Maintenance maintenance = (Maintenance)repo.GetObjectById(new Maintenance() { Id = id });
            if (maintenance == null) return NotFound();

            maintenance.DescSolution = model.DescSolution;
            maintenance.DateFin = model.DateFin;

            int res = repo.SaveObject(maintenance);

            // AJOUT : on remet le robot en état "Actif" quand la maintenance est terminée
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = maintenance.IdRobot.Value });
            Etat etatActif = repo.GetByPredicate(new Etat { Libelle = "Actif" })
                                 .Cast<Etat>().FirstOrDefault();
            robot.IdEtat = etatActif.Id;
            repo.SaveObject(robot);
          

            return res > 0 ? Ok() : StatusCode(500);
        }





        // Méthode qui renvoie les maintenances avec filtre s'il y a
        [HttpGet("GetFilteredMaintenances")]
        public IEnumerable<DTOMaintenancesGet> GetFilteredMaintenances([FromQuery] DTOMaintenancesGetFiltre filter)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));



            // Créer un objet Zone vide pour passer à GetByPredicate
            Maintenance predicate = new Maintenance();



            // Résoudre l'ID de l'utilisateur
            if (!string.IsNullOrEmpty(filter.Utilisateur))
            {
                predicate.IdUtilisateur = int.Parse(filter.Utilisateur);
            }

            // Résoudre l'ID du robot depuis son nom
            if (!string.IsNullOrEmpty(filter.Robot))
            {
                Robot r = repo.GetByPredicate(new Robot { Nom = filter.Robot })
                              .Cast<Robot>().FirstOrDefault();
                if (r != null) predicate.IdRobot = r.Id;
            }


            List<Maintenance> maintenances = repo.GetByPredicate(predicate).Cast<Maintenance>().ToList();



            // Charger les objets liés -> FK (pour le get simple)
            foreach (var maintenance in maintenances)
            {
                if (maintenance.IdUtilisateur.HasValue)
                    maintenance.Utilisateur = (Utilisateur)repo.GetObjectById(
                        new Utilisateur() { Id = maintenance.IdUtilisateur.Value });

                if (maintenance.IdRobot.HasValue)
                    maintenance.Robot = (Robot)repo.GetObjectById(
                        new Robot() { Id = maintenance.IdRobot.Value });
            }


            // Convertir en DTO
            return maintenances.Select(maintenance => new DTOMaintenancesGet
            {
                Id = maintenance.Id,
                DescPanne = maintenance.DescPanne,
                DateDebut = maintenance.DateDebut.Value,
                DescSolution = maintenance.DescSolution,
                DateFin = maintenance.DateFin,
                NomUtilisateur = maintenance.Utilisateur.Nom,
                PrenomUtilisateur = maintenance.Utilisateur.Prenom,
                Robot = maintenance.Robot.Nom,
                idRobot = maintenance.IdRobot.Value,
                idUtilisateur = maintenance.IdUtilisateur.Value,
            });
        }





    }
}
