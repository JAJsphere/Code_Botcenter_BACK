using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RepositoryPOO;

namespace AP_FINAL.Controllers
{

    [ApiController]
    [Route("Etat")]
    public class EtatController : Controller
    {
        private readonly IConfiguration _configuration;
        public EtatController(IConfiguration configuration)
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
        public IEnumerable<Etat> GetAllEtats([FromQuery] Etat b)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            List<Etat> Etats = repo.GetByPredicate(b).Cast<Etat>().ToList();
            return Etats;
        }

        [Route("Single")]
        [HttpGet]
        [Authorize]
        public Etat GetEtatById(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            Etat Etat = (Etat)repo.GetObjectById(new Etat() { Id = id });

            return Etat;
        }

        [Route("Add")]
        [HttpPut]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action
        public ActionResult<Etat> Insert(Etat Etat)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            int id = repo.SaveObject(Etat);
            if (id > 0)
            {
                return Ok(Etat);
            }
            else
            {
                return StatusCode(500);
            }
        }


        [Route("Update")]
        [HttpPost]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public ActionResult<Etat> Update(Etat Etat)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (Etat.Id > 0)
            {

                int id = repo.SaveObject(Etat);

                if (id > 0)
                {
                    return Ok(Etat);
                }
                else
                {
                    return StatusCode(500);
                }
            }
            else
            {
                return StatusCode(400);
            }
        }

        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")] // Seulement les admin peuvent réaliser l'action 
        public ActionResult<Etat> Delete(Etat Etat)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (Etat.Id > 0)
            {

                bool res = repo.DeleteObject(Etat);

                if (res)
                {
                    return Ok(Etat);
                }
                else
                {
                    return StatusCode(500);
                }
            }
            else
            {
                return StatusCode(400);
            }
        }





        // Méthode qui renvoie les états avec filtre s'il y a
        [HttpGet("GetFilteredEtats")]
        public IEnumerable<DTOEtatsGet> GetFilteredEtats([FromQuery] DTOEtatsGetFiltre filter)
        {


            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Etat vide pour passer à GetByPredicate
            Etat predicate = new Etat();


            // Appliquer uniquement les filtres fournis

            if (!string.IsNullOrEmpty(filter.Libelle))
                predicate.Libelle = filter.Libelle;


            List<Etat> etats = repo.GetByPredicate(predicate).Cast<Etat>().ToList();


            // Convertir en DTO avant de retourner -> mon DTO qui get les Zones
            return etats.Select(etat => new DTOEtatsGet
            {
                idEtat = etat.Id,
                Libelle = etat.Libelle,

            });


        }



    }
}
