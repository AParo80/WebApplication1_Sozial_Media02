namespace WebApplication1_Sozial_Media02.Models
{
    public class ChirpPeep
    {
        public int ID { get; set; }
        public int ChirpID { get; set; }
        public Chirp Chirp { get; set; }
        public int PeepID { get; set; }
        public Peep Peep { get; set; }
    }
}
