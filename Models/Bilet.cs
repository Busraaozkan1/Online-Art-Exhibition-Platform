using System; // BU SATIRI EKLEDİK: Tarih (DateTime) kullanabilmek için şart!

namespace SanatGalerisi.Models
{
    public class Bilet
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int SergiId { get; set; }
        public DateTime AlimTarihi { get; set; } = DateTime.Now;
        public string? Email { get; set; }
        
        // Navigation properties
        // Veritabanında bilet ile sergi arasındaki ilişkiyi sağlar
        public virtual Sergi? Sergi { get; set; }
    }
}