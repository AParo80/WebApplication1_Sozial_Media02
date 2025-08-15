using System.ComponentModel.DataAnnotations;

namespace WebApplication1_Sozial_Media02.Models
{
    public class Chirp
    {
        public int ID { get; set; }
        [MinLength(2, ErrorMessage = "Chirp muss mindestens 2 Zeichen lang sein.")]
        [MaxLength(123, ErrorMessage = "Chirp darf maximal 123 Zeichen lang sein.")]
        public string Content { get; set; }
        public int? UserID { get; set; }
        public User? User { get; set; }
        public DateTime CPostingDate { get; set; } = DateTime.Now;
        public List<ChirpPeep>? PeepListe { get; set; } = new List<ChirpPeep>();
        public List<UserChirpLike>? LikedFrom { get; set; } = new List<UserChirpLike>();
    }
}
