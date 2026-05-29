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
        public ActionResult<Zone> Insert(Zone Zone)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            int id = repo.SaveObject(Zone);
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
        public ActionResult<Zone> Update([FromBody] DTOZonesUpdate model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (model.IdZone <= 0)
                return StatusCode(400);

            // Récupérer la zone existante
            Zone zone = (Zone)repo.GetObjectById(new Zone() { Id = model.IdZone });
            if (zone == null)
                return NotFound();

            // Mapper les champs
            zone.NomZone = model.NomZone;

            repo.SaveObject(zone);

            return Ok(zone);
        }



        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")]
        public ActionResult Delete(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (id <= 0)
                return StatusCode(400);

            // Récupérer la zone existante
            Zone zone = (Zone)repo.GetObjectById(new Zone() { Id = id });
            if (zone == null)
                return NotFound();

            // Vérifier si des utilisateurs sont encore affectés à cette zone
            List<IBDDConnector> utilisateurs = repo.GetByPredicate(new Utilisateur() { IdZone = id });

            // Vérifier si des robots sont encore affectés à cette zone
            List<IBDDConnector> robots = repo.GetByPredicate(new Robot() { IdZone = id });

            // Si au moins un utilisateur ou robot est lié, on bloque la suppression
            if (utilisateurs.Count > 0 || robots.Count > 0)
                return BadRequest(new { title = "Vous ne pouvez pas supprimer une zone qui est encore affectée à un utilisateur ou un robot." });

            // Suppression de la zone
            bool res = repo.DeleteObject(zone);
            if (!res)
                return StatusCode(500);

            return Ok();
        }




        [Route("GetZoneByID")]
        [HttpGet]

        public DTOZonesGet GetZoneByID(int id)
        {

            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            Zone zone = new Zone();
            zone.Id = id;

            Zone zoneComplete = (Zone)repo.GetObjectById(zone);

            return new DTOZonesGet
            {
                Id = zoneComplete.Id,
                NomZone = zoneComplete.NomZone,

            };




        }




        // Méthode qui renvoie les zones avec filtre s'il y a
        [HttpGet("GetFilteredZones")]
        public IEnumerable<DTOZonesGet> GetFilteredZones([FromQuery] DTOZonesGetFiltre filter)
        {


            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Zone vide pour passer à GetByPredicate
            Zone predicate = new Zone();


            // Appliquer uniquement les filtres fournis

            if (!string.IsNullOrEmpty(filter.NomZone))
                predicate.NomZone = filter.NomZone;


            List<Zone> zones = repo.GetByPredicate(predicate).Cast<Zone>().ToList();


            // Convertir en DTO avant de retourner -> mon DTO qui get les Zones
            return zones.Select(zone => new DTOZonesGet
            {
                Id = zone.Id,
                NomZone = zone.NomZone,
 
            });


        }



    }
}
