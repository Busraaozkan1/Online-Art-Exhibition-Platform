namespace SanatGalerisi.Models
{
    public class HomeViewModel
    {
        public List<Eser> SonEserler { get; set; } = new();
        public List<Kategori> Kategoriler { get; set; } = new();
        public List<Sergi> AktifSergiler { get; set; } = new();
        public List<Egitim> GelecekEgitimler { get; set; } = new();
        
        // Buraya ekliyoruz:
        public List<Sanatci> Sanatcilar { get; set; } = new();
    }
}