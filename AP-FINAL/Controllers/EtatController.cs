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





        // Méthode qui renvoie les états avec filtre s'il y a
        [HttpGet("GetFilteredEtats")]
        public IEnumerable<DTOEtatsGet> GetFilteredEtats([FromQuery] DTOEtatsGetFiltre filter) // Reçoit un dtoetatsgetfiltre
        {

            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));


            // Créer un objet Etat vide pour passer à GetByPredicate
            Etat predicate = new Etat();


            // Appliquer uniquement les filtres fournis

            // Filter par libelle d'état
            if (!string.IsNullOrEmpty(filter.Libelle)) // Vérifie si le filtre par libelle est demandé
                predicate.Libelle = filter.Libelle; // On l'ajoute dans le prédicat 

            // Constuire la requête avec comme prédicat le filtre libelle
            List<Etat> etats = repo.GetByPredicate(predicate).Cast<Etat>().ToList();



            // Renvoyer au front la liste des états filtrés
            // Pour chaque état de la liste, on créer un objet DTOEtatGet et on le remplit avec les valeurs de l'état
            return etats.Select(etat => new DTOEtatsGet
            {
                idEtat = etat.Id,
                Libelle = etat.Libelle,

            });


        }



    }
}
