using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; // Session için gerekli
using Microsoft.EntityFrameworkCore; // Include kullanabilmek için gerekli
using SanatGalerisi.Data;
using SanatGalerisi.Models;
using System.Linq;

namespace SanatGalerisi.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password, string tip)
        {
            // Giriş denemesi anında her şeyi temizle
            HttpContext.Session.Clear();

            // DÜZELTME: Email ve Şifreyi boşluklardan temizleyerek (Trim) ara
            var kullanici = _context.Kullanicilar.FirstOrDefault(u => u.Email == email.Trim() && u.Sifre == password.Trim());

            if (kullanici != null)
            {
                // Admin kontrolü
                if (kullanici.Email == "admin@galeri.com") kullanici.Rol = "Admin";

                // KESİN ENGELLEME: Eğer yanlış kapıdaysa direkt Login sayfasına geri postala
                if ((tip != "admin" && kullanici.Rol == "Admin") || (tip == "admin" && kullanici.Rol != "Admin"))
                {
                    TempData["HataMesaji"] = "Yetkisiz giriş! Lütfen doğru paneli kullanın.";
                    return RedirectToAction("Login", new { tip = tip }); 
                }

                // Giriş Başarılı - Session Bilgilerini Yaz
                HttpContext.Session.SetString("KullaniciAdi", kullanici.KullaniciAdi ?? "");
                
                // DÜZELTME: Navbar (_Layout) ile uyumlu olması için "KullaniciRol" anahtarını kullanıyoruz
                HttpContext.Session.SetString("KullaniciRol", kullanici.Rol ?? "User");
                
                // Başarı mesajı verelim
                TempData["BasariMesaji"] = "Hoş geldiniz, " + kullanici.KullaniciAdi;
                return RedirectToAction("Index", "Home");
            }

            // Giriş başarısızsa
            TempData["HataMesaji"] = "E-posta veya şifre hatalı.";
            return RedirectToAction("Login", new { tip = tip });
        }

        [HttpPost]
        public IActionResult Register(Kullanici yeniKullanici)
        {
            // DÜZELTME: Model kontrolünden önce rol atamasını yapalım
            if (string.IsNullOrEmpty(yeniKullanici.Rol)) 
            {
                yeniKullanici.Rol = "User"; // Yeni kayıt olan herkes standart kullanıcıdır
            }

            if (ModelState.IsValid)
            {
                var varMi = _context.Kullanicilar.Any(u => u.Email == yeniKullanici.Email);
                if (varMi)
                {
                    TempData["HataMesaji"] = "Bu email adresi zaten kayıtlı!";
                    return RedirectToAction("Login");
                }

                // Veritabanına ekle ve kaydet
                _context.Kullanicilar.Add(yeniKullanici);
                _context.SaveChanges();

                TempData["BasariMesaji"] = "Üyeliğiniz başarıyla oluşturuldu! Şimdi giriş yapabilirsiniz.";
                return RedirectToAction("Login");
            }

            TempData["HataMesaji"] = "Lütfen form bilgilerini kontrol edin.";
            return RedirectToAction("Login");
        }

        // ==========================================
        // YENİ: KULLANICI ETKİNLİKLERİ VE BİLETLERİ
        // ==========================================
        public IActionResult MyEvents()
        {
            // Giriş yapmış kullanıcının adını Session'dan al
            var kullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            if (string.IsNullOrEmpty(kullaniciAdi)) return RedirectToAction("Login", "Account");

            // Veritabanından kullanıcıyı bul
            var kullanici = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi);
            if (kullanici == null) return RedirectToAction("Login", "Account");

            // Kullanıcıya ait biletleri ve eğitim kayıtlarını "Include" ile ilişkili tablolarla birlikte çek
            // View tarafında kolayca erişebilmek için ViewBag kullanıyoruz
            ViewBag.Biletler = _context.Biletler
                .Include(b => b.Sergi)
                .Where(b => b.KullaniciId == kullanici.Id)
                .ToList();

            ViewBag.Egitimler = _context.EgitimKayitlari
                .Include(ek => ek.Egitim)
                .Where(ek => ek.KullaniciId == kullanici.Id)
                .ToList();

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["BasariMesaji"] = "Başarıyla çıkış yapıldı.";
            return RedirectToAction("Index", "Home");
        }
    }
}