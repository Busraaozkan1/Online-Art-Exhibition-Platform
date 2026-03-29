using System;

namespace SanatGalerisi.Models
{
    public class EgitimKayit
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public int EgitimId { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Navigation properties
        // Bu özellik, veritabanından veri çekerken eğitimin detaylarına (isim, eğitmen vb.) ulaşmamızı sağlar.
        public virtual Egitim? Egitim { get; set; }
    }
}