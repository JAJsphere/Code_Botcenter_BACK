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
    public class Etat : BDDObject
    {

        // Attributs 
        private string libelle;


        // Getters / Setters
        public string Libelle { get => libelle; set => libelle = value; }


        // Constructeurs
        public Etat(string libelle) : base()
        {
            this.libelle = libelle;
        }

        public Etat() { }



        // Nom de la table BDD
        public override string GetTableName()
        {
            return "etat";
        }


        // Faire la correspondance entre la BDD et les paramètres de la requête
        public override Dictionary<string, string> GetInsertUpdateColumns()
        {
            return new Dictionary<string, string>
            {
                { "libelle", "@libelle" },
            };
        }


        // On donne les vraies valeurs aux placeholders
        public override List<IDataParameter> GetInsertUpdateParameters()
        {
            List<IDataParameter> parameters = new List<IDataParameter>();
            parameters.Add(new MySqlParameter("@libelle", MySqlDbType.VarChar) { Value = this.libelle });
            return parameters;
        }



        // Construire les colonnes du WHERE selon les champs renseignés
        public override Dictionary<string, string> GetPredicateColumns()
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();


            if (!string.IsNullOrEmpty(Libelle)) parameters.Add("libelle", "@libelle");

            return parameters;
        }




        // Assigner les valeurs des placeholders pour le prédicat
        public override List<IDataParameter> GetPredicateParameters()
        {
            List<IDataParameter> predicates = new List<IDataParameter>();


            if (!string.IsNullOrEmpty(Libelle)) predicates.Add(new MySqlParameter("@libelle", MySqlDbType.VarChar) { Value = this.libelle });

            return predicates;

            
        }




        //Créer une nouvelle instance d'Etat
        public override IBDDConnector getNewInstance()
        {
            return new Etat();
        }


        // Remplir l'objet depuis un DataReader
        public override void FillWithDataReader(DbDataReader reader)
        {
            this.Id = reader.GetInt32("Id");
            this.libelle = reader["libelle"].ToString();

        }
    }


}

