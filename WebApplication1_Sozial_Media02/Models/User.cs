using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.PortableExecutable;

namespace WebApplication1_Sozial_Media02.Models
{
    public class User
    {
        public int Id { get; set; }
        [MinLength(3)]
        [MaxLength(16)]
        public string Userame { get; set; }

        //[RegularExpression(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$", ErrorMessage = " keine gültige E-Mail!")]
        [EmailAddress(ErrorMessage = "Keine gültige E-Mail!")]
        public string EMail { get; set; }
        [StringLength(300, ErrorMessage = "Must be between 5 and 300 characters", MinimumLength = 5)]
        public string? Bio { get; set; }
        [Required]
        public DateTime Registration { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(255, ErrorMessage = "Must be between 5 and 255 characters", MinimumLength = 5)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password")]
        [NotMapped] // Wird NICHT in die Datenbank geschrieben
        public string ConfirmPassword { get; set; }
        // ACHTUNG: ConfirmPassword muß im Create-View erstellt werden!
        // ACHTUNG: ConfirmPassword muß im PersonController --> Create als übergabe eingetragen werden!!! 

        public string? Guid { get; set; }
        public bool IsActive { get; set; } = true;

        public string? PasswordHash { get; set; }
        public string? PasswordSalt { get; set; }
        public List<UserChirpLike>? LikedChirp { get; set; } = new List<UserChirpLike>();
    }
}
