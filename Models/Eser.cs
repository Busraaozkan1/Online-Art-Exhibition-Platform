namespace SanatGalerisi.Models
{
    public class Eser
    {
        public int Id { get; set; }
        public string? Ad { get; set; }

        // DÜZELTME: 'int' olan yeri 'int?' yaparak boş bırakılabilir hale getirdik.
        // Bu, veritabanının "Geçersiz ID" hatası vermesini engeller.
        public int? SanatciId { get; set; } 
        public virtual Sanatci? Sanatci { get; set; }

        public int YapimYili { get; set; }
        public string? Resim { get; set; }

        // DÜZELTME: Kategori ID'sini de 'int?' yaparak daha esnek hale getirdik.
        public int? KategoriId { get; set; }
        public virtual Kategori? Kategori { get; set; }
    }
}