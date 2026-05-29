using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RepositoryPOO;

namespace AP_FINAL.Controllers
{

    [ApiController]
    [Route("Fonction")]
    public class FonctionController : Controller
    {
        private readonly IConfiguration _configuration;
        public FonctionController(IConfiguration configuration)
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
        public IEnumerable<Fonction> GetAllFonctions([FromQuery] Fonction b)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            List<Fonction> Fonctions = repo.GetByPredicate(b).Cast<Fonction>().ToList();
            return Fonctions;
        }

        [Route("Single")]
        [HttpGet]
        [Authorize]
        public Fonction GetFonctionById(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            Fonction Fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = id });

            return Fonction;
        }

        [Route("Add")]
        [HttpPut]
        [Authorize(Roles = "Administrateur")]
        public ActionResult<Fonction> Insert(Fonction Fonction)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            int id = repo.SaveObject(Fonction);
            if (id > 0)
            {
                return Ok(Fonction);
            }
            else
            {
                return StatusCode(500);
            }
        }



        [Route("Update")]
        [HttpPost]
        [Authorize(Roles = "Administrateur")]
        public ActionResult<Fonction> Update([FromBody] DTOFonctionsUpdate model)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (model.IdFonction <= 0)
                return StatusCode(400);

            // Récupérer la fonction existante
            Fonction fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = model.IdFonction });
            if (fonction == null)
                return NotFound();

            // Mapper les champs
            fonction.Libelle = model.Libelle;
            repo.SaveObject(fonction);

            return Ok(fonction);
        }




        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")]
        public ActionResult Delete(int id)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            if (id <= 0)
                return StatusCode(400);

            // Récupérer la fonction existante
            Fonction fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = id });
            if (fonction == null)
                return NotFound();

            // Vérifier si des robots utilisent encore cette fonction
            List<IBDDConnector> robots = repo.GetByPredicate(new Robot() { IdFonction = id });
            if (robots.Count > 0)
                return BadRequest(new { title = "Vous ne pouvez pas supprimer une fonction qui est encore affectée à un robot" });

            // Suppression de la fonction
            bool res = repo.DeleteObject(fonction);
            if (!res)
                return StatusCode(500);

            return Ok();
        }



        // Méthode qui renvoie les fonctions avec filtre s'il y a
        [HttpGet("GetFilteredFonctions")]
        public IEnumerable<DTOFonctionsGet> GetFilteredFonctions([FromQuery] DTOFonctionsGetFiltre filter)
        {


            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Zone vide pour passer à GetByPredicate
            Fonction predicate = new Fonction();


            // Appliquer uniquement les filtres fournis
            if (!string.IsNullOrEmpty(filter.Libelle))
                predicate.Libelle = filter.Libelle;


            List<Fonction> fonctions = repo.GetByPredicate(predicate).Cast<Fonction>().ToList();


            // Convertir en DTO avant de retourner -> mon DTO qui get les fonctions
            return fonctions.Select(fonction => new DTOFonctionsGet
            {
                idFonction = fonction.Id,
                Libelle = fonction.Libelle,

            });


        }


    }
}
