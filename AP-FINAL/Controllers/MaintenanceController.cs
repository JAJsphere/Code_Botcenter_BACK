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
        public ActionResult<Maintenance> Insert(DTOMaintenancesPost model) // Reçoit un DTOMaintenancesPost
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Cherche le robot qui possède l'id model.idRobot -> on le récupère
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = model.IdRobot }); 

            // Je récupère depuis la BDD, l'état dont le libelle est Actif
            Etat etatActif = repo.GetByPredicate(new Etat { Libelle = "Actif" }).Cast<Etat>().FirstOrDefault();

            // On vérifie si le robot qu'on veut mettre en maintenance est actif
            if (robot.IdEtat != etatActif.Id)
                return StatusCode(400);

            // Création d'un objet Maintenance et remplissant ses attributs avec les valeurs de la DTO (DTOMaintenancesPost, reçu par le front)
            Maintenance maintenance = new Maintenance
            {
                // On assigne aux attributs de la classe Maintenance, les données de la dto reçue
                DescPanne = model.DescPanne, 
                DateDebut = model.DateDebut,
                IdRobot = model.IdRobot,
                IdUtilisateur = model.IdUtilisateur
            };

            int id = repo.SaveObject(maintenance); // Sauvegarde l'objet en BDD et récupère son id


            // Mettre le robot en Maintenance

            // On récupère l'état Maintenance de la table Etat
            Etat etatMaintenance = repo.GetByPredicate(new Etat { Libelle = "Maintenance" }).Cast<Etat>().FirstOrDefault();

            // On fait passer l'état de "Actif" à "Maintenance" le robot
            robot.IdEtat = etatMaintenance.Id;
            repo.SaveObject(robot); // On sauvegarde en BDD l'état du robot


            // Si id auto généré -> Maintenance créée
            if (id > 0)
            {
                return Ok(maintenance);
            }
            else
            {
                return StatusCode(500);
            }
        }





        [Route("Update")]
        [HttpPost]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult<Maintenance> Update(DTOMaintenancesUpdate model) // Reçoit un DTOMaintenancesUpdate
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // On met à jour la maintenance avec les nouvelles valeurs envoyées par la DTO
            Maintenance maintenance = new Maintenance
            {
                // Assigne aux attributs de la classe maintenance, les données envoyées par la dtoupdate
                Id = model.Id, 
                DescPanne = model.DescPanne,
                DateDebut = model.DateDebut,
                IdRobot = model.IdRobot,
                IdUtilisateur = model.IdUtilisateur,
   
            };

            int id = repo.SaveObject(maintenance); // Sauvegarde en BDD les modifs et récupère l'id 

            // Si ID auto généré -> maintenance modifiée
            if (id > 0)
            {
                return Ok(maintenance);
            }
            else
            {
                return StatusCode(500);
            }
        }




        [Route("Delete")] 
        [HttpDelete] 
        [Authorize] 
        public ActionResult Delete(int id) // Reçoit l'id de la maintenance à supprimers envoyé par le front
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Récupération de la maintenance à supprimer à partir de l'ID passé en param
            Maintenance maintenance = (Maintenance)repo.GetObjectById(new Maintenance() { Id = id });

            // Si maintenance n'existe pas -> erreur
            if (maintenance == null) 
                return NotFound();
            
            // Initialisation du robot à null 
            Robot robot = null;

            // Vérifie si la maintenance est liée à un robot (si idRobot n'est pas null)
            if (maintenance.IdRobot.HasValue)
            {
                // Récupération du robot dont l'ID correspond à l'idRobot de la maintenance (.value car IdRobot est nullable)
                robot = (Robot)repo.GetObjectById(new Robot() { Id = maintenance.IdRobot.Value });
                
            }

         
            bool res = repo.DeleteObject(new Maintenance() { Id = id }); // Suppression de la maintenance en BDD
     
            // Si res = false -> Erreur serveur
            if (!res) 
                return StatusCode(500);
    
            // Si un robot est associé à la maintenance (si on a bien trouvé un robot lié à cette maintenace)
            if (robot != null)
            {
                // Récupération de l'état "Actif" dans la base de données
                Etat etatActif = repo.GetByPredicate(new Etat { Libelle = "Actif" }).Cast<Etat>().FirstOrDefault(); // On prend le premier résultat trouvé

                // Vérifie que l'état "Actif" existe
                if (etatActif != null)
                {
                    // On met à jour l'état du robot en "Actif"
                    robot.IdEtat = etatActif.Id;
                    
                    repo.SaveObject(robot); // Sauvegarde du robot avec son nouvel état en base de données

                }
            }

            return Ok(); // Suppression réussie 
            
        }



        // Patch -> pour la clôturer
        [Route("Patch")]
        [HttpPatch]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult Patch(int id, DTOMaintenancesPatch model) // Reçoit l'id de la maintenance à modifier, et les champs à modifier
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Récupère la maintenance en BDD à partir de son ID reçu en param
            Maintenance maintenance = (Maintenance)repo.GetObjectById(new Maintenance() { Id = id });

            // Vérifie si la maintenance existe
            if (maintenance == null) 
                return NotFound();


            // Assigne aux attributs de la classe maintenance, les données envoyées par la DTOPatch
            maintenance.DescSolution = model.DescSolution;
            maintenance.DateFin = model.DateFin;

            int res = repo.SaveObject(maintenance); // Sauvegarde la maintenance avec les donnés mises à jour 



            // On remet le robot en état "Actif" quand la maintenance est terminée

            // Je récupère le robot par son ID lié à la maintenance
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = maintenance.IdRobot.Value });

            // Je récupère l'état "Actif" par son libelle 
            Etat etatActif = repo.GetByPredicate(new Etat { Libelle = "Actif" }).Cast<Etat>().FirstOrDefault();

            // Je remplace l'état du robot "En maintenance" par "Actif"
            robot.IdEtat = etatActif.Id;
            repo.SaveObject(robot); // Je sauvegarde le robot avec l'état modifié en BDD

            // res > 0 -> Au moins une ligne a été modifiée donc sauvegarde réussie
            if (res > 0)
            {
                return Ok();
            }
            else
            {
                return StatusCode(500);
            }


        }





        // Méthode qui renvoie les maintenances avec filtre s'il y a
        [HttpGet("GetFilteredMaintenances")]
        public IEnumerable<DTOMaintenancesGet> GetFilteredMaintenances([FromQuery] DTOMaintenancesGetFiltre filter) // Reçoit un DTOMaintenancesGetFiltre
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Zone vide pour passer à GetByPredicate
            Maintenance predicate = new Maintenance();


            // Si le front a renvoyé un filtre par utilisateur
            if (!string.IsNullOrEmpty(filter.Utilisateur))
            {
                predicate.IdUtilisateur = int.Parse(filter.Utilisateur); // On l'ajoute au prédicat
            }

            // Si le front a renvoyé un filtre par robot (le front renvoie une string, mais ma classe maintenance stocke l'id du robot pas son nom)
            if (!string.IsNullOrEmpty(filter.Robot))
            {
                Robot r = repo.GetByPredicate(new Robot { Nom = filter.Robot }).Cast<Robot>().FirstOrDefault(); // Je vais chercher l'id correspondant au nom du robot dans sa table
                if (r != null) predicate.IdRobot = r.Id; // Je l'ajoute au prédicat
            }

            // Constuire la requête avec comme prédicat le ou les filtres demandés
            List<Maintenance> maintenances = repo.GetByPredicate(predicate).Cast<Maintenance>().ToList();


           
            // Pour chaque maintenance de la liste renvoyé par getByPredicate -> on charge ses objets liés complets
            foreach (var maintenance in maintenances)
            {

                // Va chercher l'utilisateur complet en BDD par son ID et on remplace l'objet Utilisateur qui n'avait que l'id, par l'objet Utilisateur complet avec toutes 
                if (maintenance.IdUtilisateur.HasValue) 
                    maintenance.Utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { Id = maintenance.IdUtilisateur.Value });

                if (maintenance.IdRobot.HasValue)
                    maintenance.Robot = (Robot)repo.GetObjectById(new Robot() { Id = maintenance.IdRobot.Value });
            }



            // Je renvoie au front la liste des maintenances filtrés
            // Pour chaque maintenance de la liste, on créer un objet DTOMaintenancesGet et on la remplit avec les valeurs de la maintenance
            return maintenances.Select(maintenance => new DTOMaintenancesGet
            {
                Id = maintenance.Id, // J'assigne la valeur de l'id de l'objet Maintenance (qui vient de la BDD) au champ Id de DTOMaintenancesGet pour le renvoyer au front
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
