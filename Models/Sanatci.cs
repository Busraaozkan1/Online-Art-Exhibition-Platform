using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SanatGalerisi.Models
{
    public class Sanatci
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Sanatçı adı boş bırakılamaz.")]
        public string Ad { get; set; } = string.Empty; // 'AdSoyad' yerine 'Ad' daha yaygın kullanılır

        public string? Brans { get; set; }  // Ressam, Heykeltraş vb.

        public string? Biyografi { get; set; }

        // ÖNEMLİ: Diğer modellerle uyum için 'Resim' ismini kullandık
        public string? Resim { get; set; } 

        // Bir sanatçının birden fazla eseri olabilir (One-to-Many İlişkisi)
        public virtual ICollection<Eser> Eserler { get; set; } = new List<Eser>();
    }
}