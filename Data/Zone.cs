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

        public class Zone : BDDObject
        {
            // Attributs 
            private string nomZone;


            // Getters / Setters
            public string NomZone { get => nomZone; set => nomZone = value; }


            // Constructeurs
            public Zone(string nomZone) : base()
            {
                this.nomZone = nomZone;
            }


            public Zone() { }



            //Nom de la table BDD
            public override string GetTableName()
            {
                return "zone";
            }

            // Faire la correspondance entre la BDD et les paramètres de la requête
            public override Dictionary<string, string> GetInsertUpdateColumns()
            {
                return new Dictionary<string, string>
                {
                    { "NOMZONE", "@NOMZONE" },
                };
            }


             // On donne les vraies valeurs aux placeholders
            public override List<IDataParameter> GetInsertUpdateParameters()
            {
                List<IDataParameter> parameters = new List<IDataParameter>();
                parameters.Add(new MySqlParameter("@NOMZONE", MySqlDbType.VarChar) { Value = this.nomZone });
                return parameters;
        }



            // Construire les colonnes du WHERE selon les champs renseignés
            public override Dictionary<string, string> GetPredicateColumns()
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
            
                    if (!string.IsNullOrEmpty(NomZone)) parameters.Add("NOMZONE", "@NOMZONE");

                    return parameters;
            
            }




             // Assigner les valeurs des placeholders pour le prédicat
            public override List<IDataParameter> GetPredicateParameters()
            {
                List<IDataParameter> predicates = new List<IDataParameter>();


                if (!string.IsNullOrEmpty(NomZone)) predicates.Add(new MySqlParameter("@NOMZONE", MySqlDbType.VarChar) { Value = this.nomZone });

                return predicates;
            }




            // Créer une nouvelle instance de Zone
            public override IBDDConnector getNewInstance()
            {
                return new Zone();
            }





            // Remplir l'objet depuis un DataReader
            public override void FillWithDataReader(DbDataReader reader)
            {
                this.Id = Convert.ToInt32(reader["ID"]);
                this.nomZone = reader["NOMZONE"].ToString();

            }
        }

    }
