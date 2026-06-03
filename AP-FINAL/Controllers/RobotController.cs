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
        private readonly IConfiguration _configuration; // Pour accéder à la chaine de connexion de la BDD (appsettings.json)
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



        [Route("Single")] // Récupérer un seul robot par son ID
        [HttpGet] 
        [Authorize] 
        public Robot GetRobotById(int id)   
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection")); // Créer connexion BDD
            
            // On créer un robot vide avec juste l'ID (Robot) = cast -> Pour dire qu'on veut renvoyer un objet robot complet (correspondant à l'id passé)
            Robot Robot = (Robot)repo.GetObjectById(new Robot() { Id = id });

            // Récupérer les infos complètes de l'Etat, Zone, Utilisateur et Fonction par leur ID (je vais chercher l'objet Etat complet et je le réassigne à Robot.Etat)
            Robot.Etat = (Etat)repo.GetObjectById(new Etat() { Id = Robot.Etat.Id });
            Robot.Zone = (Zone)repo.GetObjectById(new Zone() { Id = Robot.Zone.Id });
            Robot.Utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { Id = Robot.Utilisateur.Id });
            Robot.Fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = Robot.Fonction.Id });
            return Robot;
        }
            

            [Route("Add")]
            [HttpPut]
            [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)

            // ActionResult -> Retourne soit un robot, soit code d'erreur
            // FromBody -> Les données viennent du body de la requête (le request du front)
            // Le JSON du front est mis dans l'objet DTORobotPost
        public ActionResult<Robot> Insert([FromBody] DTORobotPost model)
            {
                MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection")); // Connexion base

                // Création d'un objet Robot en remplissant ses attributs avec les valeurs de la DTO (DTORobotPost, reçu par le front)
                Robot robot = new Robot
                {
                    Nom = model.Nom, // On passe dans l'attribut Nom de la classe Robot, la valeur du Nom de la DTO
                    NumeroSerie = model.NumeroSerie,
                    IdFonction = model.Fonction, // Clés étrangères
                    IdEtat = model.Etat,
                    IdZone = model.Zone,
                    IdUtilisateur = model.Proprietaire

                };

                int id = repo.SaveObject(robot); // Insère le robot en BDD et renvoie l'id généré

                // Si id sup à 0
                if (id > 0)
                {
                    return Ok(robot); // L'insertion a réussi
                }
                else
                {
                    return StatusCode(500); // Erreur serveur
                }
            }



        [Route("Update")]
        [HttpPost]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public ActionResult<Robot> Update([FromBody] DTORobotUpdate model) // Reçoit un DTORobotUpdate par le front
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // On va chercher le robot en BDD avec l'id passé dans la DTO -> On le récup pour savoir que c'est lui qu'on modifie
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = model.Id });

            // Si le robot demandé n'existe pas en BDD -> Erreur
            if (robot == null)
                return NotFound();

            // Récupérer l'état "Maintenance" (car un robot en maintenance ne peut pas être modifié)
            // On va chercher en BDD l'état dont le libellé est "Maintenance" et on le stocke dans etatMaintenance
            Etat etatMaintenance = repo.GetByPredicate(new Etat { Libelle = "Maintenance" }).Cast<Etat>().FirstOrDefault();

            // On compare l'id du robot avec l'id de l'était maintenance, si c'est les mêmes -> Robot en est maintenance
            if (robot.IdEtat == etatMaintenance.Id) 
                return StatusCode(400); // Donc refuse la modification de ce robot    

            // Si quelqu'un entre manuellement l'était en maintenance à un robot -> refus (ex : modification d'un robot, impossible de mettre l'état maintenance de force)
            if (model.Etat == etatMaintenance.Id)
                return StatusCode(400);
      
            // On met à jour le robot avec les nouvelles valeurs envoyées par la DTO
            robot.Nom = model.Nom; // On assigne aux attributs de la classe robot, les valeurs des champs de DTORobotUpdate
            robot.NumeroSerie = model.NumeroSerie;
            robot.IdFonction = model.Fonction;
            robot.IdEtat = model.Etat;
            robot.IdZone = model.Zone;
            robot.IdUtilisateur = model.Proprietaire;

            repo.SaveObject(robot); // On sauvegarde le robot modifié en base
            return Ok(robot);
        }




        [Route("Delete")]
        [HttpDelete]
        [Authorize] // Tous les utilisateurs connectés peuvent réaliser l'action (admin et user)
        public async Task<ActionResult> Delete(int id) // Prend un ID en paramètre depuis l'URL (envoyé par le front)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Récupérer le robot existant en BDD par l'id renvoyé par le front
            Robot robot = (Robot)repo.GetObjectById(new Robot() { Id = id });

            // Si le robot n'existe pas en BDD -> erreur
            if (robot == null)
                return NotFound();

            
            bool res = repo.DeleteObject(robot); // Je supprime le robot de la BDD et renvoie une reponse 

            // si false -> Erreur serveur
            if (!res)
                return StatusCode(500);

            return Ok(); // Renvoie code 200 au front -> Suppression réussie 
        }




        // Méthode qui renvoie les robots avec filtres s'il y a 
        [HttpGet("GetFilteredRobots")]
        public IEnumerable<DTORobotGet> GetFilteredRobots([FromQuery] DTORobotGetFiltre filter) // Reçoit un DTORobotGetFiltre par le front
        {
            // FromQuery -> Les filtres arrivent depuis l'URL


            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Robot vide qu'on va remplir uniquement avec les filtres fournis par le front pour ensuite le passer à getbypredicate
            Robot predicate = new Robot();


            // Appliquer uniquement les filtres fournis (pour zone, fonction, etat -> Je dois trouver leur ID au lieu de leur nom, donc je fais un select dans leur table respective, car dans Robot je stocke des ID pas des noms)

            // Si le front a renvoyé un filtre par zone
            if (!string.IsNullOrEmpty(filter.Zone))
            {
                // On cherche la zone en BDD par son nom, on prend le premier résultat (le front me renvoie une string, mais ma classe stocke un id, donc je vais chercher l'id de la string envoyée par le front)
                Zone z = repo.GetByPredicate(new Zone { NomZone = filter.Zone }).Cast<Zone>().First();
                if (z != null) predicate.IdZone = z.Id; // Si une zone est bien renvoyée, on ajoute son ID dans le prédicat
            }

            // Si le front a renvoyé un filtre par état
            if (!string.IsNullOrEmpty(filter.Etat))
            {
                // On cherche l'état en BDD par son libelle et on recupere le premier resultat
                Etat e = repo.GetByPredicate(new Etat { Libelle = filter.Etat }).Cast<Etat>().First();
                if (e != null) predicate.IdEtat = e.Id; // Si bien récupéré -> Ajout ID prédicat
            }

            // Si le front a renvoyé un propriétaire (stocké en string), on convertit son ID en INT et on l'ajoute au prédicat
            if (!string.IsNullOrEmpty(filter.Proprietaire) && int.TryParse(filter.Proprietaire, out int idProprio)) // Si conversion réussit -> stockée dans idProprio
            {
                predicate.IdUtilisateur = idProprio;
            }

            // Si le front a renvoyé une fonction 
            if (!string.IsNullOrEmpty(filter.Fonction))
            {
                // On cherche la fonction en BDD par son libelle et on recup le premier resultat
                Fonction f = repo.GetByPredicate(new Fonction { Libelle = filter.Fonction }).Cast<Fonction>().FirstOrDefault();
                if (f != null) predicate.IdFonction = f.Id; // Si bien récup -> Ajout ID au prédicat
            }

            // Si front a renvoyé un nom (pas besoin d'aller chercher en BDD, car attribut nom stocke direct le nom en string, pas un id)
            if (!string.IsNullOrEmpty(filter.Nom))
            {
                predicate.Nom = filter.Nom;
            }


            // On éxécute le getByPredicate avec le prédicat qu'on a rempli avec tous les filtres et on récup liste de robots correspondante
            // Exemple de résultat : SELECT * FROM robot WHERE IDZONE = 2 (ou plusieurs, si plusieurs)
            List<Robot> robots = repo.GetByPredicate(predicate).Cast<Robot>().ToList();



            // Pour chaque robot de la liste renvoyé par getByPredicate -> on charge ses objets liés complets
            foreach (var robot in robots)
            {
             
                // Va chercher la zone complète en BDD par son ID et on remplace l'objet Zone qui n'avait que l'id, par l'objet zone complet avec toutes les infos
                if (robot.Zone?.Id > 0) // Verifie si la zone existe avec ID valide (? -> rend à null et évite crash)
                    robot.Zone = (Zone)repo.GetObjectById(new Zone() { Id = robot.Zone.Id });

                if (robot.Etat?.Id > 0)
                    robot.Etat = (Etat)repo.GetObjectById(new Etat() { Id = robot.Etat.Id });

                if (robot.Utilisateur?.Id > 0)
                    robot.Utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { Id = robot.Utilisateur.Id });

                if (robot.Fonction?.Id > 0)
                    robot.Fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = robot.Fonction.Id });
            }


                // Je renvoie au front la liste des robots filtrés
                // Pour chaque robot de la liste, on créer un objet DTORobotGet et on la remplit avec les valeurs du robot
                return robots.Select(robot => new DTORobotGet
                {
                    IdRobot = robot.Id, // J'assigne à ma DTO la valeur de l'id de mon robot récupéré en BDD
                    Nom = robot.Nom,
                    NumeroSerie = robot.NumeroSerie,
                    Zone = robot.Zone?.NomZone ?? "Inconnue", // Si Zone pas null -> On prend son libelle, sinon "Inconnu"
                    Etat = robot.Etat?.Libelle ?? "Inconnu",
                    PrenomProprietaire = robot.Utilisateur?.Prenom ?? "Inconnu",
                    NomProprietaire = robot.Utilisateur?.Nom ?? "Inconnu",
                    Fonction = robot.Fonction?.Libelle ?? "Inconnue",
                    idEtat = robot.IdEtat ?? 0, // Si id null -> On met 0 
                    idZone = robot.IdZone ?? 0,
                    idFonction = robot.IdFonction ?? 0,
                    idProprietaire = robot.IdUtilisateur ?? 0


                });


        }
    }
}
    