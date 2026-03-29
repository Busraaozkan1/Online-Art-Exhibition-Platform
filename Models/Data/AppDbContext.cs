using Microsoft.EntityFrameworkCore;
// Modellerin bulunduğu klasörü kesin olarak tanınması için ekledik
using SanatGalerisi.Models;

namespace SanatGalerisi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // --- GALERİ TABLOLARI ---

        public DbSet<Eser> Eserler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Sanatci> Sanatcilar { get; set; }


        // --- ETKİNLİK VE EĞİTİM TABLOLARI ---

        public DbSet<Sergi> Sergiler { get; set; }

        // EĞİTİM TABLOSUNU BURAYA EKLEDİK:
        public DbSet<Egitim> Egitimler { get; set; }

        // İLETİŞİM MESAJLARI TABLOSU (Kırmızı hataları çözmek için eklendi):
        public DbSet<IletisimMesaj> IletisimMesajlari { get; set; }
        
        // --- YENİ EKLENEN BİLET VE KAYIT TABLOLARI ---
        public DbSet<Bilet> Biletler { get; set; }
        public DbSet<EgitimKayit> EgitimKayitlari { get; set; }
    }
}