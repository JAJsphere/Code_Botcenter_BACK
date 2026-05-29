using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RepositoryPOO;

namespace AP_FINAL.Controllers
{

    [ApiController]
    [Route("Robot")]
    public class RobotController : Controller
    {
        private readonly IConfiguration _configuration;
        public RobotController(IConfiguration configuration)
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
        public IEnumerable<Robot> GetAllRobots([FromQuery] Robot b)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            List<Robot> Robots = repo.GetByPredicate(b).Cast<Robot>().ToList();
            return Robots;
        }

        [Route("Single")]
        [HttpGet]
        [Authorize]
        public Robot GetRobotById(int id)   
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            Robot Robot = (Robot)repo.GetObjectById(new Robot() { Id = id });

            Robot.Etat = (Etat)repo.GetObjectById(new Etat() { Id = Robot.Etat.Id });
            Robot.Zone = (Zone)repo.GetObjectById(new Zone() { Id = Robot.Zone.Id });
            Robot.Utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { Id = Robot.Utilisateur.Id });
            Robot.Fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = Robot.Fonction.Id });

            return Robot;
        }


            [Route("Add")]
            [HttpPut]
            [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult<Robot> Insert([FromBody] DTORobotPost model)
            {
                MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

                // Mapper le DTO vers l'objet Robot
                Robot robot = new Robot
                {
                    Nom = model.Nom,
                    NumeroSerie = model.NumeroSerie,
                    IdFonction = model.Fonction,
                    IdEtat = model.Etat,
                    IdZone = model.Zone,
                    IdUtilisateur = model.Proprietaire

                };

                int id = repo.SaveObject(robot);
                if (id > 0)
                {
                    return Ok(robot);
                }
                else
                {
                    return StatusCode(500);
                }
            }

        [Route("Update")]
        [HttpPost]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult<Robot> Update([FromBody] DTORobotUpdate model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (model.Id <= 0)
                return StatusCode(400);

            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = model.Id });
            if (robot == null)
                return NotFound();

            // Récupérer l'état Maintenance
            Etat etatMaintenance = repo.GetByPredicate(new Etat { Libelle = "Maintenance" })
                                       .Cast<Etat>().FirstOrDefault();

            // Si le robot est EN maintenance -> on refuse
            if (robot.IdEtat == etatMaintenance.Id)
                return StatusCode(400);

            // Si on essaie de forcer l'état Maintenance manuellement -> on refuse
            if (model.Etat == etatMaintenance.Id)
                return StatusCode(400);
      

            robot.Nom = model.Nom;
            robot.NumeroSerie = model.NumeroSerie;
            robot.IdFonction = model.Fonction;
            robot.IdEtat = model.Etat;
            robot.IdZone = model.Zone;
            robot.IdUtilisateur = model.Proprietaire;

            repo.SaveObject(robot);
            return Ok(robot);
        }




        [Route("Delete")]
        [HttpDelete]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public async Task<ActionResult> Delete(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (id <= 0)
                return StatusCode(400);

            // Récupérer le robot existant
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = id });
            if (robot == null)
                return NotFound();

            // Supprimer le robot
            bool res = repo.DeleteObject(robot);
            if (!res)
                return StatusCode(500);

            return Ok();
        }




        // Méthode qui renvoie les robots avec filtres s'il y a 
        [HttpGet("GetFilteredRobots")]
        public IEnumerable<DTORobotGet> GetFilteredRobots([FromQuery] DTORobotGetFiltre filter)
        {


            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Robot vide pour passer à GetByPredicate
            Robot predicate = new Robot();


            // Appliquer uniquement les filtres fournis
            if (!string.IsNullOrEmpty(filter.Zone))
            {
                Zone z = repo.GetByPredicate(new Zone { NomZone = filter.Zone })
                             .Cast<Zone>().First();
                if (z != null) predicate.IdZone = z.Id;
            }

            if (!string.IsNullOrEmpty(filter.Etat))
            {
                Etat e = repo.GetByPredicate(new Etat { Libelle = filter.Etat })
                             .Cast<Etat>().First();
                if (e != null) predicate.IdEtat = e.Id;
            }

            if (!string.IsNullOrEmpty(filter.Proprietaire) && int.TryParse(filter.Proprietaire, out int idProprio))
            {
                predicate.IdUtilisateur = idProprio;
            }

            if (!string.IsNullOrEmpty(filter.Fonction))
            {
                Fonction f = repo.GetByPredicate(new Fonction { Libelle = filter.Fonction })
                                 .Cast<Fonction>().FirstOrDefault();
                if (f != null) predicate.IdFonction = f.Id;
            }

            if (!string.IsNullOrEmpty(filter.Nom))
            {
                predicate.Nom = filter.Nom;
            }


            List<Robot> robots = repo.GetByPredicate(predicate).Cast<Robot>().ToList();




            // Charger les objets liés -> pour les clés étrangères
            foreach (var robot in robots)
            {
                if (robot.Zone?.Id > 0)
                    robot.Zone = (Zone)repo.GetObjectById(new Zone() { Id = robot.Zone.Id });

                if (robot.Etat?.Id > 0)
                    robot.Etat = (Etat)repo.GetObjectById(new Etat() { Id = robot.Etat.Id });

                if (robot.Utilisateur?.Id > 0)
                    robot.Utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { Id = robot.Utilisateur.Id });

                if (robot.Fonction?.Id > 0)
                    robot.Fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = robot.Fonction.Id });
            }



                // Convertir en DTO avant de retourner -> mon DTO qui get les Robots
                return robots.Select(robot => new DTORobotGet
                {
                    IdRobot = robot.Id,
                    Nom = robot.Nom,
                    NumeroSerie = robot.NumeroSerie,
                    Zone = robot.Zone?.NomZone ?? "Inconnue",
                    Etat = robot.Etat?.Libelle ?? "Inconnu",
                    PrenomProprietaire = robot.Utilisateur?.Prenom ?? "Inconnu",
                    NomProprietaire = robot.Utilisateur?.Nom ?? "Inconnu",
                    Fonction = robot.Fonction?.Libelle ?? "Inconnue",
                    idEtat = robot.IdEtat ?? 0,
                    idZone = robot.IdZone ?? 0,
                    idFonction = robot.IdFonction ?? 0,
                    idProprietaire = robot.IdUtilisateur ?? 0


                });


        }
    }
}
    