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
            //Attributs 
            private string nomZone;


            //Getters / Setters
            public string NomZone { get => nomZone; set => nomZone = value; }


            //Constructeurs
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

            //Colonnes pour insert / update
            public override Dictionary<string, string> GetInsertUpdateColumns()
            {
                return new Dictionary<string, string>
                {
                    { "NOMZONE", "@NOMZONE" },
                };
            }


            //Paramètres pour insert / update
            public override List<IDataParameter> GetInsertUpdateParameters()
            {
                List<IDataParameter> parameters = new List<IDataParameter>();
                parameters.Add(new MySqlParameter("@NOMZONE", MySqlDbType.VarChar) { Value = this.nomZone });
                return parameters;
            }



            //Colonnes pour le WHERE (prédicat)
            public override Dictionary<string, string> GetPredicateColumns()
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
            
                    if (!string.IsNullOrEmpty(NomZone)) parameters.Add("NOMZONE", "@NOMZONE");

                    return parameters;
            
            }




            //Paramètres pour le WHERE (prédicat)
            public override List<IDataParameter> GetPredicateParameters()
            {
                List<IDataParameter> predicates = new List<IDataParameter>();


                if (!string.IsNullOrEmpty(NomZone)) predicates.Add(new MySqlParameter("@NOMZONE", MySqlDbType.VarChar) { Value = this.nomZone });

                return predicates;
            }




            //Créer une nouvelle instance de Zone
            public override IBDDConnector getNewInstance()
            {
                return new Zone();
            }





            //Remplir l'objet depuis un DataReader
            public override void FillWithDataReader(DbDataReader reader)
            {
                this.Id = Convert.ToInt32(reader["ID"]);
                this.nomZone = reader["NOMZONE"].ToString();

            }
        }

    }
