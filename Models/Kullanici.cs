namespace SanatGalerisi.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        
        // string.Empty ve soru işareti (?) kullanımı, 
        // ileride "boş veri" yüzünden programın çökmesini engeller.
        public string KullaniciAdi { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Sifre { get; set; } = string.Empty;
        
        // Yeni eklediğimiz Rol alanı: Varsayılan olarak herkes "User" (Kullanıcı) olur.
        public string Rol { get; set; } = "User";
    }
}