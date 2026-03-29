using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SanatGalerisi.Models
{
    public class Sergi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sergi başlığı zorunludur.")]
        [Display(Name = "Sergi Adı")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Başlangıç tarihi zorunludur.")]
        [Display(Name = "Başlangıç Tarihi")]
        public DateTime BaslangicTarihi { get; set; }

        [Required(ErrorMessage = "Bitiş tarihi zorunludur.")]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime BitisTarihi { get; set; }

        [Display(Name = "Konum / Salon")]
        public string? Konum { get; set; }

        [Display(Name = "Sergi Görseli")]
        public string? Resim { get; set; }

        public bool AktifMi { get; set; } = true;

        // Bilet fiyatı artık zorunlu ve para birimi formatında
        [Required(ErrorMessage = "Lütfen bilet fiyatını giriniz.")]
        [Range(0, 10000, ErrorMessage = "Fiyat 0 ile 10.000 TL arasında olmalıdır.")]
        [Column(TypeName = "decimal(18,2)")] // Veritabanında para birimi hassasiyeti için
        [Display(Name = "Bilet Fiyatı")]
        public decimal BiletFiyati { get; set; } 
    }
}