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

        // POST: api/auth/register
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = model.Email,
                Nom = model.Nom,
                Prenom = model.Prenom,
                IdZone = model.IdZone,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            await _userManager.AddToRoleAsync(user, model.IdRole);

            // Insérer aussi dans ta table Utilisateur
            MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));
            Utilisateur utilisateur = new Utilisateur
            {
                Prenom = model.Prenom,
                Nom = model.Nom,
                IdZone = model.IdZone,
                IdUser = user.Id  // GUID d'AspNetUsers
            };
            repo.SaveObject(utilisateur);

            var roles = await _userManager.GetRolesAsync(user);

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

        // POST: api/auth/login
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Vérifier que l'utilisateur existe
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            // Vérifier le mot de passe
            var isValidPassword = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isValidPassword)
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            // Générer les tokens
            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.GenerateAccessToken(user, roles);
            var refreshToken = _tokenService.GenerateRefreshToken();

            return Ok(new LoginResponseDTO
            {

                accessToken = token,
                refreshToken = refreshToken,
                expiresIn = 10800,
                user = new DTOUtilisateursConnex
                {
                    IdUser = user.Id,
                    Email = user.Email, 
                    Pseudo = user.UserName,
                    Roles = roles
                }
            });
        }


        // GET: api/utilisateurs
        [HttpGet("Search")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _userManager.Users.ToList();
            var result = new List<object>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                // Récupérer l'utilisateur dans la table Utilisateur via son IDUSER (GUID)
                // Pour avoir accès à son ID int (clé primaire interne)
                MysqlRepository repo = new MysqlRepository(_configuration.GetConnectionString("DefaultConnection"));
                Utilisateur utilisateur = (Utilisateur)repo.GetObjectById(new Utilisateur() { IdUser = user.Id });

                result.Add(new DTOUtilisateursGet
                {
                    Id = utilisateur?.Id ?? 0,  // ID int de la table Utilisateur (pour lien avec Robot par exemple)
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


        // GET: api/auth/me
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
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            if (user == null)
                return NotFound(new { message = "Utilisateur non trouvé" });

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword
            );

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