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
    public class Maintenance : BDDObject
    {

        //Attributs 
        private string descPanne;
        private DateTime? dateDebut;
        private string descSolution;
        private DateTime? dateFin;
        private int? idRobot;
        private int? idUtilisateur;
        private Utilisateur utilisateur;
        private Robot robot;


        //Constructeurs
        public Maintenance(string descPanne, DateTime dateDebut, string descSolution, DateTime dateFin, int idRobot, int idUtilisateur) : base()
        {
            this.DescPanne = descPanne;
            this.DateDebut = dateDebut;
            this.DescSolution = descSolution;
            this.DateFin = dateFin;
            this.IdUtilisateur = idUtilisateur;
            this.IdRobot = idRobot;
        }

        public Maintenance() { }


        //Getters / Setters
        public string DescPanne { get => descPanne; set => descPanne = value; }
        public DateTime? DateDebut { get => dateDebut; set => dateDebut = value; }
        public string DescSolution { get => descSolution; set => descSolution = value; }
        public DateTime? DateFin { get => dateFin; set => dateFin = value; }
        public Utilisateur Utilisateur { get => utilisateur; set => utilisateur = value; }
        public Robot Robot { get => robot; set => robot = value; }
        public int? IdRobot { get => idRobot; set => idRobot = value; }
        public int? IdUtilisateur { get => idUtilisateur; set => idUtilisateur = value; }



        // Nom de la table BDD
        public override string GetTableName()
        {
            return "Maintenance";
        }

        // Faire la correspondance entre la BDD et les paramètres de la requête
        public override Dictionary<string, string> GetInsertUpdateColumns()
        {
            return new Dictionary<string, string>
                {
                    { "DESCPANNE", "@DESCPANNE" },
                    { "DATEDEBUT", "@DATEDEBUT" },
                    { "DESCSOLUTION", "@DESCSOLUTION" },
                    { "DATEFIN", "@DATEFIN" },
                    { "IDUTILISATEUR", "@IDUTILISATEUR" },
                    { "IDROBOT", "@IDROBOT" }
                };
        }


        // On donne les vraies valeurs aux placeholders
        public override List<IDataParameter> GetInsertUpdateParameters()
        {
            List<IDataParameter> parameters = new List<IDataParameter>();
            parameters.Add(new MySqlParameter("@DESCPANNE", MySqlDbType.VarChar) { Value = this.descPanne });
            parameters.Add(new MySqlParameter("@DATEDEBUT", MySqlDbType.DateTime) { Value = this.dateDebut });
            parameters.Add(new MySqlParameter("@DESCSOLUTION", MySqlDbType.VarChar) { Value = this.descSolution });
            parameters.Add(new MySqlParameter("@DATEFIN", MySqlDbType.DateTime) { Value = this.dateFin });
            parameters.Add(new MySqlParameter("@IDUTILISATEUR", MySqlDbType.Int32) { Value = this.idUtilisateur });
            parameters.Add(new MySqlParameter("@IDROBOT", MySqlDbType.Int32) { Value = this.idRobot });
            return parameters;
        }



        // Construire les colonnes du WHERE selon les champs renseignés
        public override Dictionary<string, string> GetPredicateColumns()
        {

            Dictionary<string, string> parameters = new Dictionary<string, string>();


            if (!string.IsNullOrEmpty(DescPanne)) parameters.Add("DESCPANNE", "@DESCPANNE");
            if (this.DateDebut.HasValue) parameters.Add("DATEDEBUT", "@DATEDEBUT");
            if (!string.IsNullOrEmpty(DescSolution)) parameters.Add("DESCSOLUTION", "@DESCSOLUTION");
            if (this.DateFin.HasValue) parameters.Add("DATEFIN", "@DATEFIN");
            if (this.IdUtilisateur.HasValue) parameters.Add("IDUTILISATEUR", "@IDUTILISATEUR");
            if (this.IdRobot.HasValue) parameters.Add("IDROBOT", "@IDROBOT");
                
            return parameters;
        }



        // Assigner les valeurs des placeholders pour le prédicat
        public override List<IDataParameter> GetPredicateParameters()
        {
            List<IDataParameter> predicates = new List<IDataParameter>();

            if (!string.IsNullOrEmpty(DescPanne)) predicates.Add(new MySqlParameter("@DESCPANNE", MySqlDbType.VarChar) { Value = this.descPanne });
            if (this.DateDebut.HasValue) predicates.Add(new MySqlParameter("@DATEDEBUT", MySqlDbType.DateTime) { Value = this.dateDebut });
            if (!string.IsNullOrEmpty(DescSolution)) predicates.Add(new MySqlParameter("@DESCSOLUTION", MySqlDbType.VarChar) { Value = this.descSolution });
            if (this.DateFin.HasValue) predicates.Add(new MySqlParameter("@DATEFIN", MySqlDbType.DateTime) { Value = this.dateFin });
            if (this.IdUtilisateur.HasValue) predicates.Add(new MySqlParameter("@IDUTILISATEUR", MySqlDbType.Int32) { Value = this.idUtilisateur });
            if (this.IdRobot.HasValue) predicates.Add(new MySqlParameter("@IDROBOT", MySqlDbType.Int32) { Value = this.idRobot });

            return predicates;
        }



        // Créer une nouvelle instance d'Utilisateur
        public override IBDDConnector getNewInstance()
        {
            return new Maintenance();
        }





        // Remplir l'objet depuis un DataReader
        public override void FillWithDataReader(DbDataReader reader)
        {
            this.Id = Convert.ToInt32(reader["ID"]);
            this.descPanne = reader["DESCPANNE"].ToString();
            this.dateDebut = Convert.ToDateTime(reader["DATEDEBUT"]);
            this.descSolution = reader["DESCSOLUTION"] == DBNull.Value ? null : reader["DESCSOLUTION"].ToString();
            this.dateFin = reader["DATEFIN"] == DBNull.Value ? null : Convert.ToDateTime(reader["DATEFIN"]);


            this.IdUtilisateur = Convert.ToInt32(reader["IDUTILISATEUR"]);
            this.Utilisateur = new Utilisateur{ Id = this.IdUtilisateur.Value };

            this.IdRobot = Convert.ToInt32(reader["IDROBOT"]);
            this.Robot = new Robot{ Id = this.IdRobot.Value };



        }
    }

}
    