using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using RepositoryPOO;

namespace AP_FINAL.Controllers
{

    [ApiController]
    [Route("Zone")]
    public class ZoneController : Controller
    {
        private readonly IConfiguration _configuration;
        public ZoneController(IConfiguration configuration)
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
        public IEnumerable<Zone> GetAllZones([FromQuery] Zone b)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            List<Zone> Zones = repo.GetByPredicate(b).Cast<Zone>().ToList();
            return Zones;
        }



        [Route("Single")]
        [HttpGet]
        [Authorize]
        public Zone GetZoneById(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            Zone Zone = (Zone)repo.GetObjectById(new Zone() { Id = id });

            return Zone;
        }


        [Route("Add")]
        [HttpPut]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public ActionResult<Zone> Insert(Zone Zone) // Je suis censée recevoir la DTO pas l'objet entier (marche car l'objet zone et ma dto ont les memes champs, donc ASPNET mappe sans pb)
        { // Recoit un objet Zone   

            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            int id = repo.SaveObject(Zone); // On sauvegarde la zone en bdd, et on recupere l'id auto généré

            // Vérifie si bien un id auto généré -> succès
            if (id > 0)
            {
                return Ok(Zone);
            }
            else
            {
                return StatusCode(500);
            }   
        }


        [Route("Update")]
        [HttpPost]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public ActionResult<Zone> Update([FromBody] DTOZonesUpdate model) // Recoit un DTOZoneUpdate du front
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // On va chercher en BDD la zone qui a l'ID passé dans la DTO 
            Zone zone = (Zone)repo.GetObjectById(new Zone() { Id = model.IdZone });

            // Si zone n'existe pas -> erreur
            if (zone == null)
                return NotFound();

            // Mapper le champ
            zone.NomZone = model.NomZone;

            repo.SaveObject(zone); // Sauvegarder dans la base les modifs

            return Ok(zone); 
        }



        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")]
        public ActionResult Delete(int id) // Reçoit un id du front
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Récupérer la zone avec l'id passé par la DTO
            Zone zone = (Zone)repo.GetObjectById(new Zone() { Id = id });

            // Si zone n'existe pas -> Erreur
            if (zone == null)
                return NotFound();


            // Vérifier si des utilisateurs sont encore affectés à cette zone (car peut pas supprimer une zone si déjà assignée à qlq)
            // On cherche tous les utilisateurs qui ont l'ID de la zone donnée par le DTO lié à eux
            List<IBDDConnector> utilisateurs = repo.GetByPredicate(new Utilisateur() { IdZone = id });

            // Vérifier si des robots sont encore affectés à cette zone (car peut pas supprimer une zone si déjà assignée à robot)
            List<IBDDConnector> robots = repo.GetByPredicate(new Robot() { IdZone = id });

            // Si au moins un utilisateur ou robot est lié, on bloque la suppression
            if (utilisateurs.Count > 0 || robots.Count > 0)
                return BadRequest(new { title = "Vous ne pouvez pas supprimer une zone qui est encore affectée à un utilisateur ou un robot." });

           
            bool res = repo.DeleteObject(zone);  // Suppression de la zone en BDD et renvoie réponse

            // Si false -> Erreur serveur
            if (!res)
                return StatusCode(500);

            return Ok();
        }



        // Récupérer une zone par son ID (récupérer l'objet zone complet grâce à son ID)
        [Route("GetZoneByID")]
        [HttpGet]

        public DTOZonesGet GetZoneByID(int id) // Reçoit l'id de la zone envoyé par le front
        {

            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            Zone zone = new Zone(); // Créer zone vide
            zone.Id = id; // On lui assigne l'ID reçu par le front en param
            
            // On va chercher la zone complète grâce à l'id qu'on a passé dans zone.id
            Zone zoneComplete = (Zone)repo.GetObjectById(zone); // La fonction prend l'objet et recup son ID

            // On renvoie au front un DTOZonesGet avec les champs nécessaires
            return new DTOZonesGet
            {
                Id = zoneComplete.Id,
                NomZone = zoneComplete.NomZone,

            };
        }




        // Méthode qui renvoie les zones avec filtre s'il y a
        [HttpGet("GetFilteredZones")]
        public IEnumerable<DTOZonesGet> GetFilteredZones([FromQuery] DTOZonesGetFiltre filter) // Reçoit un DTOZonesGetFiltre du front
        {


            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Créer un objet Zone vide qu'on va remplir uniquement avec les filtres fournis par le front pour ensuite le passer à getbypredicate
            Zone predicate = new Zone();

            // Appliquer uniquement les filtres fournis

            // Filter par nom de zone
            if (!string.IsNullOrEmpty(filter.NomZone)) // Vérifier si filtre par nom est demandé
                predicate.NomZone = filter.NomZone; // On l'ajoute au prédicat

            // Constuire la requête avec comme prédicat le filtre nomZone
            List<Zone> zones = repo.GetByPredicate(predicate).Cast<Zone>().ToList();

            // Renvoyer au front la liste des zones filtrées
            // Pour chaque zone de la liste, on créer un objet DTOZonesGet et on le remplit avec les valeurs de la zone
            return zones.Select(zone => new DTOZonesGet
            {
                Id = zone.Id,
                NomZone = zone.NomZone,
 
            });


        }



    }
}
