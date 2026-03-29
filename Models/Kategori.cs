using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SanatGalerisi.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Koleksiyon adı zorunludur.")]
        public string Ad { get; set; } = string.Empty;
        
        public string? Aciklama { get; set; } // Kategori açıklaması için

        // Görsel yükleme sistemimizle uyumlu olması için 'Resim' adını kullanıyoruz
        public string? Resim { get; set; } 

        // İLİŞKİ: Bir kategori altında birçok eser listelenebilir.
        // 'virtual' eklemek EF Core'un bu listeyi daha kolay yönetmesini sağlar.
        public virtual ICollection<Eser> Eserler { get; set; } = new List<Eser>();
    }
}