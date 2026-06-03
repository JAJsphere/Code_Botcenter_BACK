using AP_FINAL.DBContext;
using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RepositoryPOO;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;



namespace AP_FINAL.Controllers
{
    [ApiController]
    [Route("Auth")]
    public class AuthController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenService _tokenService;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            ITokenService tokenService,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _configuration = configuration;
        }




        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model) // Reçoit un ResgisterDTO
        {

            // Vérifie que les données reçues respectent les règles définies dans mon RegisterDTO (Required, et EmailAddress)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Création de l'objet AppUser en remplissant ses attributs par les valeurs reçue par la DTO du front
            var user = new AppUser
            {
                UserName = model.Email, // Provient d'ItentityUser
                Nom = model.Nom,
                Prenom = model.Prenom,
                IdZone = model.IdZone,
                Email = model.Email // Provient d'ItentityUser
            };

            // Insertion de l'utilisateur dans AspNetUsers via Identity (hash mdp automatique) + vérification du résultat
            var result = await _userManager.CreateAsync(user, model.Password);

            // Si l'insertion a échoué -> on renvoie une 400 au front avec la liste des erreurs.
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            // result.Errors.Select(e => e.Description) -> Parcourt toutes les erreurs et récupère juste leur message lisible, ex : "L'email est déjà utilisé"

            // Assigne le rôle reçu du front (model.IdRole) à l'utilisateur dans la table AspNetUserRoles via Identity
            await _userManager.AddToRoleAsync(user, model.IdRole);

            // Identity possède sa propre connexion à la BDD gérée par aspnet automatiquement


            // Connexion à la base -> Pour s'occuper de ma classe Utilisateur 
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));

            // Création d'un objet Utilisateur en remplissant ses attributs avec les valeurs de la DTO (RegisterDTO, reçu par le front)
            Utilisateur utilisateur = new Utilisateur
            {
                Prenom = model.Prenom,
                Nom = model.Nom,
                IdZone = model.IdZone,
                IdUser = user.Id  // GUID d'AspNetUsers
            };
            repo.SaveObject(utilisateur); // Sauvegarde en BDD


            // Récupération du rôle pour le renvoyer au front dans la réponse (car le rôle est dans aspnetusersroles)
            var roles = await _userManager.GetRolesAsync(user);

            // Renvoie un code 200 de succès au front ainsi qu'un objet JSON qui contient un message de confirmation, l'objet user contenant toutes ses infos
            // new tout seul = objet anonyme -> pas besoin d'une classe, juste pour structurer le JSON
            return Ok(new
            {
                message = "Inscription réussie",
                user = new
                {
                    idUser = user.Id,
                    nom = user.Nom,
                    prenom = user.Prenom,
                    email = user.Email,
                    username = user.UserName,
                    roles = roles,
                    zones = user.IdZone
                }
            });
        }





        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model) // Reçoit un LoginDTO par le front
        {

            // Vérifie que les données reçues respectent les règles définies dans mon RegisterDTO (Required, EmailAddress)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Vérifier que l'utilisateur existe
            // Va chercher dans AspNetUsers si un utilisateur existe avec cet email (envoyé par DTO)
            var user = await _userManager.FindByEmailAsync(model.Email);

            // Vérifie s'il existe 
            if (user == null)
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            // Vérifier le mot de passe
            // CheckPasswordAsync -> Compare le mdp reçu du front avec le hash stocké dans AspNetUsers (user contient tout dont passwordhash)
            var isValidPassword = await _userManager.CheckPasswordAsync(user, model.Password);
            // Si le mdp ne correspond pas
            if (!isValidPassword)
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            // Générer les tokens
            var roles = await _userManager.GetRolesAsync(user); // Récupère les rôles de l'utilisateur dans aspnetusersroles
            var token = _tokenService.GenerateAccessToken(user, roles); // Génère le token avec les infos de l'utilisateur et ses rôles dedans
            var refreshToken = _tokenService.GenerateRefreshToken(); // Génère le token de refresh pour renouveler le JWT quand il expire sans se reco (non utilisé)
            

            // Envoie d'un code 200 de succès au front avec l'objet LoginResponseDTO contenant des infos sur le token et l'utilisateur
            return Ok(new LoginResponseDTO
            {
                // Infos token
                accessToken = token,
                refreshToken = refreshToken,
                expiresIn = 10800,
                user = new DTOUtilisateursConnex // Infos de l'utilisateur connecté
                {
                    IdUser = user.Id,
                    Email = user.Email, 
                    Pseudo = user.UserName,
                    Roles = roles
                }
            });
        }




        [HttpGet("Search")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _userManager.Users.ToList(); // Récupère tous les utilisateurs depuis aspnetusers
            var result = new List<object>(); // Liste vide qui va contenir les DTO (object -> pas de type spécifique)

            // Pour chaque utilisateur d'aspNetUsers -> on construit son DTO
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user); // On récupère les rôles de l'utilisateur


                MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection")); // Connexion base


                // Récupère l'utilisateur de la table Utilisateur via son GUID pour avoir accès à son ID int (car aspnet n'a que le GUID)
                Utilisateur utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { IdUser = user.Id });

                // Construction du DTO en fusionnant les données d'identity et Utilisateur, et l'ajoute à result
                result.Add(new DTOUtilisateursGet
                {
                    // On remplit la DTO par les valeurs des deux sources (utilisateur.Id -> ma table, user.Id -> aspnet)
                    Id = utilisateur?.Id ?? 0,  // ID int de la table Utilisateur 
                    IdUser = user.Id,           // GUID AspNetUsers
                    Prenom = user.Prenom,
                    Nom = user.Nom,
                    Zone = user.IdZone.Value,
                    Login = user.Email,
                    Role = roles.FirstOrDefault() ?? "Aucun"
                });
            }

            return Ok(result);
        }




        // Non utilisé
        [HttpGet("Me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            // Récupérer l'utilisateur depuis le token JWT
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user == null)
                return NotFound(new { message = "Utilisateur non trouvé" });

            var roles = await _userManager.GetRolesAsync(user);

            return Ok(new
            {
                id = user.Id,
                email = user.Email,
                username = user.UserName,
                roles = roles,
                emailConfirmed = user.EmailConfirmed
            });
        }




        [HttpPut("ChangePwd")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model) // Reçoit un changePasswordDTO
        {
            // Vérifie que les données du ChangePasswordDto respectent les règles ([Required], [MinLength(8)]...)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Récupère l'ID de l'utilisateur connecté depuis son JWT (ClaimTypes -> C'est une classe avec plein de constantes prédéfinies pour accéder aux infos courantes d'un token, et NameIdentifier contient l'id)) 
            var user = await _userManager.FindByIdAsync(userId!); // Va chercher l'utilisateur dans aspnetusers via son id récupéré dans le token 

            // Si l'utilisateur n'existe pas -> 404 au front
            if (user == null)
                return NotFound(new { message = "Utilisateur non trouvé" });

            // Changement du mot de passe via Identity (vérification ancien mdp + hash du nouveau)
            var result = await _userManager.ChangePasswordAsync(user,model.CurrentPassword,model.NewPassword);

            // Si le changement a échoué -> 400 avec les erreurs au front
            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            return Ok(new { message = "Mot de passe modifié avec succès" });
        }
    }


    public class RegisterDto
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le rôle est obligatoire.")]
        public string IdRole { get; set; }

        [Required(ErrorMessage = "La zone est obligatoire.")]
        public int IdZone { get; set; }
    }


    public class LoginDto
    {
        [Required(ErrorMessage = "L'email est obligatoire.")]
        [EmailAddress(ErrorMessage = "L'adresse email n'est pas valide.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        public string Password { get; set; } = string.Empty;
    }


    public class LoginResponseDTO
    {

        public string accessToken { get; set; } = string.Empty;
        public string refreshToken { get; set; } = string.Empty;
        public int expiresIn { get; set; }
        public DTOUtilisateursConnex user { get; set; }

    }
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Le mot de passe actuel est obligatoire.")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nouveau mot de passe est obligatoire.")]
        [MinLength(8, ErrorMessage = "Le nouveau mot de passe doit contenir au moins {1} caractères.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}