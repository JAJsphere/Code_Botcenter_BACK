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
    public class Robot : BDDObject
    {
        //Attributs

        private string nom;
        private string numeroSerie;
        private int? idFonction;
        private int? idEtat;
        private int? idZone;
        private int? idUtilisateur;
        private Fonction fonction;
        private Etat etat;
        private Zone zone;
        private Utilisateur utilisateur;


        //Getters / Setters
        public string Nom { get => nom; set => nom = value; }
        public string NumeroSerie { get => numeroSerie; set => numeroSerie = value; }
        public Fonction Fonction { get => fonction; set => fonction = value; }
        public Etat Etat { get => etat; set => etat = value; }
        public Zone Zone { get => zone; set => zone = value; }
        public Utilisateur Utilisateur { get => utilisateur; set => utilisateur = value; }
        public int? IdFonction { get => idFonction; set => idFonction = value; }
        public int? IdEtat { get => idEtat; set => idEtat = value; }
        public int? IdZone { get => idZone; set => idZone = value; }
        public int? IdUtilisateur { get => idUtilisateur; set => idUtilisateur = value; }




        //Constructeurs
        public Robot(string nom, string numeroSerie, int idFonction, int idEtat, int idZone, int idUtilisateur) : base()
        {
            this.nom = nom;
            this.numeroSerie = numeroSerie;
            this.idFonction = idFonction;
            this.idEtat = idEtat;
            this.idZone = idZone;
            this.idUtilisateur = idUtilisateur;
        }

        public Robot() { }





        // Nom de la table BDD
        public override string GetTableName()
        {
            return "robot";
        }


        // Faire la correspondance entre la BDD et les paramètres de la requête
        public override Dictionary<string, string> GetInsertUpdateColumns()
        {
            return new Dictionary<string, string>
            {
                { "NOM", "@NOM" },
                { "NUMEROSERIE", "@NUMEROSERIE" },
                { "IDFONCTION", "@IDFONCTION" },
                { "IDETAT", "@IDETAT" },
                { "IDZONE", "@IDZONE" },
                { "IDUTILISATEUR", "@IDUTILISATEUR" }
            };
        }


        // On donne les vraies valeurs aux placeholders
        public override List<IDataParameter> GetInsertUpdateParameters()
        {
            List<IDataParameter> parameters = new List<IDataParameter>();
            parameters.Add(new MySqlParameter("@NOM", MySqlDbType.VarChar) { Value = this.nom });
            parameters.Add(new MySqlParameter("@NUMEROSERIE", MySqlDbType.VarChar) { Value = this.numeroSerie });
            parameters.Add(new MySqlParameter("@IDFONCTION", MySqlDbType.Int32) { Value = this.idFonction });
            parameters.Add(new MySqlParameter("@IDETAT", MySqlDbType.Int32) { Value = this.idEtat });
            parameters.Add(new MySqlParameter("@IDZONE", MySqlDbType.Int32) { Value = this.idZone });
            parameters.Add(new MySqlParameter("@IDUTILISATEUR", MySqlDbType.Int32) { Value = this.idUtilisateur });
            return parameters;
        }



        // Construire les colonnes du WHERE selon les champs renseignés 
        public override Dictionary<string, string> GetPredicateColumns()
        {

            Dictionary<string, string> parameters = new Dictionary<string, string>();

            // Parameters.add -> Ajoute d'une condition dans le where
            if (!string.IsNullOrEmpty(Nom)) parameters.Add("NOM", "@NOM" );
            if (!string.IsNullOrEmpty(NumeroSerie)) parameters.Add ("NUMEROSERIE", "@NUMEROSERIE" );
            if (this.IdFonction.HasValue) parameters.Add("IDFONCTION", "@IDFONCTION");
            if (this.IdEtat.HasValue) parameters.Add("IDETAT", "@IDETAT");
            if (this.IdZone.HasValue) parameters.Add("IDZONE", "@IDZONE");
            if (this.IdUtilisateur.HasValue) parameters.Add("IDUTILISATEUR", "@IDUTILISATEUR");
            return parameters;      

        }




        // Assigner les valeurs des placeholders pour le prédicat
        public override List<IDataParameter> GetPredicateParameters()
        {
            List<IDataParameter> predicates = new List<IDataParameter>();

            if (!string.IsNullOrEmpty(Nom)) predicates.Add(new MySqlParameter("@NOM", MySqlDbType.VarChar) { Value = this.nom });
            if (!string.IsNullOrEmpty(NumeroSerie)) predicates.Add(new MySqlParameter("@NUMEROSERIE", MySqlDbType.VarChar) { Value = this.numeroSerie });
            if (this.IdFonction.HasValue) predicates.Add(new MySqlParameter("@IDFONCTION", MySqlDbType.Int32) { Value = this.IdFonction });
            if (this.IdEtat.HasValue) predicates.Add(new MySqlParameter("@IDETAT", MySqlDbType.Int32) { Value = this.IdEtat });
            if (this.IdZone.HasValue) predicates.Add(new MySqlParameter("@IDZONE", MySqlDbType.Int32) { Value = this.IdZone });
            if (this.IdUtilisateur.HasValue) predicates.Add(new MySqlParameter("@IDUTILISATEUR", MySqlDbType.Int32) { Value = this.IdUtilisateur });
            return predicates;
        }




        // Créer un robot vide qu'on va remplir juste après
        // Une instance = une ligne renvoyée en BDD
        public override IBDDConnector getNewInstance()
        {
            return new Robot();
        }


        // Remplissage de l'objet avec les valeurs retournées par la requête faite à la BDD -> Lire depuis la BDD
        public override void FillWithDataReader(DbDataReader reader)
        {
            // On prend la valeur qu'on lit en base "ID", on la convertit (car le reader renvoie chaque valeur en object), et on l'assigne à l'id (venant de BDDObject)
            this.Id = Convert.ToInt32(reader["ID"]);
            this.nom = reader["NOM"].ToString();
            this.numeroSerie = reader["NUMEROSERIE"].ToString();

            // On lit l'ID de la fonction renvoyée
            this.IdFonction = Convert.ToInt32(reader["IDFONCTION"]);
            // Puis on créer une nouvelle fonction avec l'id récupéré
            this.Fonction = new Fonction { Id = this.IdFonction.Value };

            this.IdEtat = Convert.ToInt32(reader["IDETAT"]);
            this.Etat = new Etat { Id = this.IdEtat.Value };

            this.IdZone = Convert.ToInt32(reader["IDZONE"]);
            this.Zone = new Zone { Id = this.IdZone.Value };

            // On vérifie si l'idutilisateur existe ou pas en base 
            this.IdUtilisateur = reader["IDUTILISATEUR"] == DBNull.Value ? null : Convert.ToInt32(reader["IDUTILISATEUR"]);
            // S'il existe on créer l'objet Utilisateur en lui donnant l'id récupéré en base
            if (this.IdUtilisateur.HasValue)
                this.Utilisateur = new Utilisateur { Id = this.IdUtilisateur.Value };
        }
    }


}
