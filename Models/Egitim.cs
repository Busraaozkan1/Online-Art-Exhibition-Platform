using System;
using System.ComponentModel.DataAnnotations;

namespace SanatGalerisi.Models
{
    public class Egitim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Eğitim adı zorunludur.")]
        public string Baslik { get; set; } = string.Empty;

        public string? Aciklama { get; set; }

        public string? Egitmen { get; set; } // Sanatçı listesinden de seçtirebiliriz ama şimdilik metin olsun

        [Required(ErrorMessage = "Tarih zorunludur.")]
        public DateTime Tarih { get; set; }

        public decimal Ucret { get; set; }

        public int Kontenjan { get; set; }

        // Kursun kapak görseli
        public string? Resim { get; set; }
    }
}