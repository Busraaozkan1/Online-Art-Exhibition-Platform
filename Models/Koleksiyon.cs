namespace SanatGalerisi.Models
{
    public class Koleksiyon
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        
        public List<Eser> Eserler { get; set; } = new List<Eser>();
    }
}