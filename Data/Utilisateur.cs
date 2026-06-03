using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using RepositoryPOO;

namespace Data
{
    public class Utilisateur : BDDObject
    {

        //Attributs 
        private string idUser; // Pour aspnet
        private string prenom;
        private string nom;
        private int? idZone;
        private Zone zone;
     


        //Constructeurs 
        public Utilisateur(string idUser, string prenom, string nom, int idZone) : base()
        {
            this.IdUser = idUser;
            this.Prenom = prenom;
            this.Nom = nom;
            this.idZone = idZone;

        }


        public Utilisateur() { }


        //Getters / Setters 
        public string Prenom { get => prenom; set => prenom = value; }
        public string Nom { get => nom; set => nom = value; }
        public Zone Zone { get => zone; set => zone = value; }
        public int? IdZone { get => idZone; set => idZone = value; }
        public string IdUser { get => idUser; set => idUser = value; }






        //Nom de la table BDD
        public override string GetTableName()
        {
            return "Utilisateur";
        }

        //Colonnes pour insert / update
        public override Dictionary<string, string> GetInsertUpdateColumns()
        {
            return new Dictionary<string, string>
            {
                { "IDUSER", "@IDUSER" },
                { "PRENOM", "@PRENOM" },
                { "NOM", "@NOM" },
                { "IDZONE", "@IDZONE" }
            };
        }


        //Paramètres pour insert / update
        public override List<IDataParameter> GetInsertUpdateParameters()
        {
            List<IDataParameter> parameters = new List<IDataParameter>();
            parameters.Add(new MySqlParameter("@IDUSER", MySqlDbType.VarChar) { Value = this.idUser });
            parameters.Add(new MySqlParameter("@PRENOM", MySqlDbType.VarChar) { Value = this.prenom });
            parameters.Add(new MySqlParameter("@NOM", MySqlDbType.VarChar) { Value = this.nom });
            parameters.Add(new MySqlParameter("@IDZONE", MySqlDbType.Int32) { Value = this.idZone });
            return parameters;
        }



        //Colonnes pour le WHERE (prédicat)
        public override Dictionary<string, string> GetPredicateColumns()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();


            if (!string.IsNullOrEmpty(Prenom)) parameters.Add("PRENOM", "@PRENOM");
            if (!string.IsNullOrEmpty(Nom)) parameters.Add("NOM", "@NOM");
            if (this.IdZone.HasValue) parameters.Add("IDZONE", "@IDZONE");

            return parameters;
        }

    


        //Paramètres pour le WHERE (prédicat)
        public override List<IDataParameter> GetPredicateParameters()
        {
            List<IDataParameter> predicates = new List<IDataParameter>();

           
                if (!string.IsNullOrEmpty(Prenom)) predicates.Add(new MySqlParameter("@PRENOM", MySqlDbType.VarChar) { Value = this.prenom });
                if (!string.IsNullOrEmpty(Nom)) predicates.Add(new MySqlParameter("@NOM", MySqlDbType.VarChar) { Value = this.nom });
                if (this.IdZone.HasValue) predicates.Add(new MySqlParameter("@IDZONE", MySqlDbType.Int32) { Value = this.idZone });

            return predicates;
        }



        // Je personnalise la méthode de la classe mère pour chercher soit par GUID soit par ID int
        // Pour trouver un utilisateur précis par sa clé primaire (par soit ID int, soit GUID)
        public override Dictionary<string, string> GetPrimaryKeyColumn()
        {
                // On vérifie si l'id d'aspnet est rempli 
                if (!string.IsNullOrEmpty(this.idUser))

                // Rempli -> On cherche par GUID
                return new Dictionary<string, string> { { "IDUSER", "@IDUSER" } };

                // Sinon -> Par ID Int 
            return new Dictionary<string, string> { { "ID", "@ID" } };
        }


        // Assigner les valeurs des clés primaires 
        public override List<IDataParameter> GetPrimaryKeyParameters()
        {
            // On vérifie que l'id d'aspnet est rempli
            if (!string.IsNullOrEmpty(this.idUser))
            {
                return new List<IDataParameter>
            {
            // On assigne la valeur au guid aspnet
            new MySqlParameter("@IDUSER", MySqlDbType.VarChar) { Value = this.idUser } 
        };
            }
            return new List<IDataParameter>
    {
                // Sinon -> c'est un ID int, donc on assigne la valeur à l'id
        new MySqlParameter("@ID", MySqlDbType.Int32) { Value = this.Id }
    };
        }




        //Créer une nouvelle instance d'Utilisateur
        public override IBDDConnector getNewInstance()
        {
            return new Utilisateur();
        }



        //Remplir l'objet depuis un DataReader
        public override void FillWithDataReader(DbDataReader reader)
        {
            this.Id = Convert.ToInt32(reader["ID"]); // ID interne BDDObject
            this.IdUser = reader["IDUSER"].ToString();  // ID de ma classe en string pour aspnetuser
            this.prenom = reader["PRENOM"].ToString();
            this.nom = reader["NOM"].ToString();


            this.idZone = Convert.ToInt32(reader["IDZONE"]);
            this.Zone = new Zone { Id = this.idZone.Value };

        }
    }

}
