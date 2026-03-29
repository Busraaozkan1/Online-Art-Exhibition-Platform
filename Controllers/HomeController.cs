using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SanatGalerisi.Models; 
using SanatGalerisi.Data; 
using System.Net;
using System.Net.Mail;

namespace SanatGalerisi.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    // ==========================================
    // 1. ANA SAYFA VE FİLTRELEME
    // ==========================================

    public IActionResult Index()
    {
        var model = new HomeViewModel();

        model.Kategoriler = _context.Kategoriler.ToList();
        model.SonEserler = _context.Eserler.ToList();
        model.AktifSergiler = _context.Sergiler.ToList();
        model.Sanatcilar = _context.Sanatcilar.ToList(); 

        return View(model);
    }

    [HttpGet]
    public IActionResult EserFiltrele(string? search, int? kategoriId)
    {
        var sorgu = _context.Eserler.AsQueryable();

        // Arama kutusu filtresi (Hata vermemesi için null kontrolü eklendi)
        if (!string.IsNullOrEmpty(search))
        {
            string s = search.ToLower();
            sorgu = sorgu.Where(e => e.Ad != null && e.Ad.ToLower().Contains(s));
        }

        // Kategori/Koleksiyon filtresi
        if (kategoriId.HasValue && kategoriId.Value > 0)
        {
            sorgu = sorgu.Where(e => e.KategoriId == kategoriId.Value);
        }

        // JSON formatında sonuçları dön
        var sonuclar = sorgu.Select(e => new {
            ad = e.Ad ?? "İsimsiz Eser",
            resim = e.Resim ?? "default.jpg",
            id = e.Id
        }).ToList();

        return Json(sonuclar);
    }

    // ==========================================
    // 2. DETAY SAYFALARI (Koleksiyon & Sergi)
    // ==========================================

    public IActionResult KoleksiyonDetay(int id)
    {
        var koleksiyon = _context.Kategoriler
            .Include(k => k.Eserler)
            .FirstOrDefault(k => k.Id == id);

        if (koleksiyon == null) return NotFound();

        return View(koleksiyon);
    }

    public IActionResult SergiDetay(int id)
    {
        var sergi = _context.Sergiler.FirstOrDefault(s => s.Id == id);
        if (sergi == null) return NotFound();
        
        return View(sergi);
    }

    // ==========================================
    // 3. BİLET VE ÖDEME İŞLEMLERİ (Mail Gönderimi)
    // ==========================================

    public IActionResult Tickets()
    {
        var sergiler = _context.Sergiler.ToList(); 
        return View(sergiler);
    }

    public IActionResult Checkout(string amount)
    {
        ViewBag.Amount = amount;
        return View();
    }

    [HttpPost]
    public IActionResult CompleteOrder(string email, string name, string amount)
    {
        try 
        {
            var senderEmail = "nisanagehankrcgl@gmail.com";
            var appPassword = "janz vfmd fdgw cpvi "; 

            using (var message = new MailMessage(senderEmail, email))
            {
                message.Subject = "Bilet Onayı - Artera";
                message.Body = $"<h5>Merhaba {name},</h5><p>{amount} TL tutarındaki biletiniz onaylandı. Keyifli geziler dileriz!</p>";
                message.IsBodyHtml = true;

                using (var client = new SmtpClient("smtp.gmail.com", 587))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(senderEmail, appPassword);
                    client.Send(message);
                }
            }

            // --- YENİ: VERİTABANINA BİLET KAYDI EKLEME ---
            var kullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
            if (!string.IsNullOrEmpty(kullaniciAdi))
            {
                var kullanici = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi);
                if (kullanici != null)
                {
                    // Şimdilik sistemdeki ilk sergiyi veya genel bir sergiyi bağlıyoruz
                    // Eğer Checkout'tan sergiId geliyorsa onu kullanmak daha profesyonel olur
                    var aktifSergi = _context.Sergiler.FirstOrDefault();
                    
                    if (aktifSergi != null)
                    {
                        var yeniBilet = new Bilet
                        {
                            KullaniciId = kullanici.Id,
                            SergiId = aktifSergi.Id,
                            Email = email,
                            AlimTarihi = DateTime.Now
                        };
                        _context.Biletler.Add(yeniBilet);
                        _context.SaveChanges();
                    }
                }
            }
            // --- BİLET KAYDI BİTTİ ---

            ViewBag.Message = "Mail başarıyla gönderildi!";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Mail gönderilirken veya bilet kaydedilirken hata oluştu.");
            ViewBag.Message = "Hata: " + ex.Message;
        }

        return View("OrderSuccess"); 
    }

    // ==========================================
    // 4. İLETİŞİM VE DİĞER SAYFALAR
    // ==========================================

    public IActionResult Contact() 
    {
        return View();
    }

    [HttpPost]
    public IActionResult MesajGonder(IletisimMesaj model)
    {
        if (ModelState.IsValid)
        {
            _context.IletisimMesajlari.Add(model);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Mesajınız başarıyla iletildi! Teşekkür ederiz.";
            return RedirectToAction("Index");
        }
        return View("Contact", model);
    }

    public IActionResult Education()
    {
        var egitimler = _context.Egitimler.ToList();
        return View(egitimler);
    }

    public IActionResult Privacy() => View();

    // ==========================================
    // 5. EĞİTİM KAYIT İŞLEMLERİ (Yeni eklendi)
    // ==========================================

    [HttpPost]
    public IActionResult EgitimeKaydol(int egitimId)
    {
        // Session'dan giriş yapan kullanıcıyı al
        var kullaniciAdi = HttpContext.Session.GetString("KullaniciAdi");
        
        if (string.IsNullOrEmpty(kullaniciAdi))
        {
            TempData["HataMesaji"] = "Eğitime kayıt olmak için lütfen giriş yapın.";
            return RedirectToAction("Login", "Account");
        }

        var kullanici = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == kullaniciAdi);
        if (kullanici != null)
        {
            // Mükerrer kayıt kontrolü (Aynı eğitime tekrar kayıt olmasın)
            var varMi = _context.EgitimKayitlari.Any(k => k.KullaniciId == kullanici.Id && k.EgitimId == egitimId);
            
            if (!varMi)
            {
                var yeniKayit = new EgitimKayit
                {
                    KullaniciId = kullanici.Id,
                    EgitimId = egitimId,
                    KayitTarihi = DateTime.Now
                };
                _context.EgitimKayitlari.Add(yeniKayit);
                _context.SaveChanges();
                TempData["BasariMesaji"] = "Eğitime başarıyla kayıt oldunuz!";
            }
            else
            {
                TempData["HataMesaji"] = "Bu eğitime zaten kayıtlısınız.";
            }
        }

        // Kayıt sonrası kullanıcıyı biletlerim/eğitimlerim sayfasına yönlendir
        return RedirectToAction("MyEvents", "Account");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}