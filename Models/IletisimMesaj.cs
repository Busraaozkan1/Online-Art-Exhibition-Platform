namespace SanatGalerisi.Models
{
    public class IletisimMesaj
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Konu { get; set; } = string.Empty;
        public string Mesaj { get; set; } = string.Empty;
        public DateTime GonderimTarihi { get; set; } = DateTime.Now;
    }
}