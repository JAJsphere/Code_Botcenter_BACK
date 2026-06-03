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
        public ActionResult<Fonction> Insert(Fonction Fonction) // Pareil incohérence -> Je passe pas DTOFonctionsPost mais l'objet Fonction -> Marche car les champs sont les mêmes dans la classe et dans ma dto (aspnet va mapper tout seul)
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            int id = repo.SaveObject(Fonction); // Sauvegarde directement l'objet fonction et recup id auto généré

            // Vérifie si y'a bien un ID auto généré -> Succès
            if (id > 0)
            {
                return Ok(Fonction);
            }
            else
            {
                return StatusCode(500); // Erreur serveur
            }
        }



        [Route("Update")]
        [HttpPost]
        [Authorize(Roles = "Administrateur")]
        public ActionResult<Fonction> Update([FromBody] DTOFonctionsUpdate model) // Reçoit une DTOFonctionsUpdate
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // On va chercher en BDD la fonction qui a l'ID passé dans la DTO 
            Fonction fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = model.IdFonction });

            // Si la fonctio n'existe pas -> erreur
            if (fonction == null)
                return NotFound();

            // Mapper le champ
            fonction.Libelle = model.Libelle;

            repo.SaveObject(fonction); // Sauvegarde en BDD les modifs

            return Ok(fonction);
        }




        [Route("Delete")]
        [HttpDelete]
        [Authorize(Roles = "Administrateur")]
        public ActionResult Delete(int id) // Reçoit un l'id d'une fonction par le front
        {
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Récupérer la fonction existante
            Fonction fonction = (Fonction)repo.GetObjectById(new Fonction() { Id = id });

            // Vérifie si la fonction existe 
            if (fonction == null)
                return NotFound();

            // Vérifier si des robots utilisent encore cette fonction (car peut pas supprimer une fonction assignée à un robot)
            List<IBDDConnector> robots = repo.GetByPredicate(new Robot() { IdFonction = id });

            // Si au moins un robot est assigné à une fonction -> peut pas supprimer
            if (robots.Count > 0)
                return BadRequest(new { title = "Vous ne pouvez pas supprimer une fonction qui est encore affectée à un robot" });

            
            bool res = repo.DeleteObject(fonction); // Suppression de la fonction en BDD 

            // Si res = fasle -> erreur serveur
            if (!res)
                return StatusCode(500);

            return Ok();
        }



        // Méthode qui renvoie les fonctions avec filtre s'il y a
        [HttpGet("GetFilteredFonctions")]
        public IEnumerable<DTOFonctionsGet> GetFilteredFonctions([FromQuery] DTOFonctionsGetFiltre filter) // Reçoit une dtofonctiongetfiltres
        {

            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Créer un objet Zone vide pour passer à GetByPredicate
            Fonction predicate = new Fonction();

            // Appliquer uniquement les filtres fournis

            // Vérifie si un filtre par libelle a été envoyé
            if (!string.IsNullOrEmpty(filter.Libelle))
                predicate.Libelle = filter.Libelle; // On ajoute dans le predicat le libelle de la fonction reçue

            // Constuire la requête avec comme prédicat le filtre libelle
            List<Fonction> fonctions = repo.GetByPredicate(predicate).Cast<Fonction>().ToList();


            // Renvoyer au front la liste des fonctions filtrées
            // Pour chaque fonction de la liste, on créer un objet DTOFonctionsGet et on le remplit avec les valeurs de la fonction
            return fonctions.Select(fonction => new DTOFonctionsGet
            {
                idFonction = fonction.Id,
                Libelle = fonction.Libelle,

            });


        }


    }
}
