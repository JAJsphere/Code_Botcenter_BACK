        public class DTOUtilisateursGet
        {

                public required int Id {  get; set; } // ID int de ma classe utilisateur pour les champs fonctionnant avec l'id en int 
                public required string IdUser { get; set; }  // ID string pour aspnet pour les champs fonctionnant avec le GUID
                public required string Prenom { get; set; }
                public required string Nom { get; set; }
                public required int Zone { get; set; } // Id
                public required string Login { get; set; } = "Inconnu";
                public required string Role { get; set; } = "Inconnu";
    

        }
    