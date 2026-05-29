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
        private string idUser;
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



        // Override pour préciser la colonne de recherche selon le contexte
        // Si IdUser est rempli (string GUID) -> on cherche par IDUSER (lien avec AspNetUsers)
        // Sinon -> on cherche par ID (int, clé primaire interne)
        public override Dictionary<string, string> GetPrimaryKeyColumn()
        {
            if (!string.IsNullOrEmpty(this.idUser))
                return new Dictionary<string, string> { { "IDUSER", "@IDUSER" } };
            return new Dictionary<string, string> { { "ID", "@ID" } };
        }

        // Override pour préciser les paramètres de recherche selon le contexte
        // Si IdUser est rempli (string GUID) -> on passe @IDUSER en paramètre
        // Sinon -> on passe @ID (int) en paramètre
        public override List<IDataParameter> GetPrimaryKeyParameters()
        {
            if (!string.IsNullOrEmpty(this.idUser))
            {
                return new List<IDataParameter>
        {
            new MySqlParameter("@IDUSER", MySqlDbType.VarChar) { Value = this.idUser }
        };
            }
            return new List<IDataParameter>
    {
        new MySqlParameter("@ID", MySqlDbType.Int32) { Value = this.Id }
    };
        }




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
