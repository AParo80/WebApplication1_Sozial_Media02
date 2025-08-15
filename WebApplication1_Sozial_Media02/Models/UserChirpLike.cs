namespace WebApplication1_Sozial_Media02.Models
{
    public class UserChirpLike
    {
        public int Id { get; set; }
        public int UserID { get; set; }
        public User User { get; set; }
        public int ChirpId { get; set; }
        public Chirp Chirp { get; set; }
    }
}
