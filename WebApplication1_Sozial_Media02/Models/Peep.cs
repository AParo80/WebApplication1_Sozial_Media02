namespace WebApplication1_Sozial_Media02.Models
{
    public class Peep
    {
        public int ID { get; set; }
        public string Term { get; set; }
        public List<ChirpPeep>? ChirpListe { get; set; } = new List<ChirpPeep>();
    }
}
