using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore; 
using SanatGalerisi.Models; 
using SanatGalerisi.Data;   
using System.Linq;
using System.IO;
using System.Threading.Tasks;

public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    private bool IsAdmin()
    {
        var rol = HttpContext.Session.GetString("KullaniciRol"); 
        return rol == "Admin";
    }

    // Ortak Resim Kaydetme Yardımcı Metodu (Kod tekrarını önlemek için)
    private async Task<string?> ResimKaydet(IFormFile? dosya)
    {
        if (dosya == null || dosya.Length == 0) return null;
        
        var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
        if (!Directory.Exists(klasorYolu)) Directory.CreateDirectory(klasorYolu);

        var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(dosya.FileName);
        var yol = Path.Combine(klasorYolu, dosyaAdi);

        using (var stream = new FileStream(yol, FileMode.Create))
        {
            await dosya.CopyToAsync(stream);
        }
        return dosyaAdi;
    }

    // ==========================================
    // 1. ESER YÖNETİMİ
    // ==========================================
    public IActionResult Index()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account", new { tip = "admin" });
        var eserler = _context.Eserler.Include(e => e.Kategori).ToList();
        return View(eserler);
    }

    [HttpGet] public IActionResult Create() { 
        if (!IsAdmin()) return RedirectToAction("Login", "Account", new { tip = "admin" }); 
        ViewBag.Kategoriler = _context.Kategoriler.ToList(); 
        return View(); 
    }

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Eser yeniEser, IFormFile ResimDosyasi)
    {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            yeniEser.Resim = await ResimKaydet(ResimDosyasi);
            _context.Eserler.Add(yeniEser); 
            await _context.SaveChangesAsync(); 
            return RedirectToAction("Index");
        }
        ViewBag.Kategoriler = _context.Kategoriler.ToList();
        return View(yeniEser);
    }

    [HttpGet] public IActionResult Edit(int id) { 
        var eser = _context.Eserler.Find(id); 
        ViewBag.Kategoriler = _context.Kategoriler.ToList(); 
        return View(eser); 
    }
    
    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Eser guncelEser, IFormFile? ResimDosyasi)
    {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            var mevcut = await _context.Eserler.AsNoTracking().FirstOrDefaultAsync(x => x.Id == guncelEser.Id);
            var yeniResim = await ResimKaydet(ResimDosyasi);
            guncelEser.Resim = yeniResim ?? mevcut?.Resim;

            _context.Eserler.Update(guncelEser); 
            await _context.SaveChangesAsync(); 
            return RedirectToAction("Index");
        }
        ViewBag.Kategoriler = _context.Kategoriler.ToList();
        return View(guncelEser);
    }

    [HttpPost] public async Task<IActionResult> Delete(int id) { 
        var eser = _context.Eserler.Find(id); 
        if (eser != null) { _context.Eserler.Remove(eser); await _context.SaveChangesAsync(); } 
        return RedirectToAction("Index"); 
    }

    // ==========================================
    // 2. KATEGORİ YÖNETİMİ
    // ==========================================
    public IActionResult Kategoriler() => View(_context.Kategoriler.ToList());

    [HttpGet] public IActionResult KategoriEkle() => View();

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> KategoriEkle(Kategori k, IFormFile? KategoriResmi) {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            k.Resim = await ResimKaydet(KategoriResmi);
            _context.Kategoriler.Add(k); await _context.SaveChangesAsync(); 
            return RedirectToAction("Kategoriler");
        }
        return View(k);
    }

    [HttpGet] public IActionResult KategoriDuzenle(int id) => View(_context.Kategoriler.Find(id));

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> KategoriDuzenle(Kategori k, IFormFile? KategoriResmi) {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            var mevcut = await _context.Kategoriler.AsNoTracking().FirstOrDefaultAsync(x => x.Id == k.Id);
            var yeniResim = await ResimKaydet(KategoriResmi);
            k.Resim = yeniResim ?? mevcut?.Resim;

            _context.Update(k); await _context.SaveChangesAsync(); 
            return RedirectToAction("Kategoriler");
        }
        return View(k);
    }

    [HttpPost] public async Task<IActionResult> KategoriSil(int id) { 
        var k = _context.Kategoriler.Find(id); 
        if (k != null) { _context.Kategoriler.Remove(k); await _context.SaveChangesAsync(); }
        return RedirectToAction("Kategoriler"); 
    }

    // ==========================================
    // 3. SANATÇI YÖNETİMİ
    // ==========================================
    public IActionResult Sanatcilar() => View(_context.Sanatcilar.ToList());

    [HttpGet] public IActionResult SanatciEkle() => View();

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> SanatciEkle(Sanatci s, IFormFile? SanatciResmi) {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            s.Resim = await ResimKaydet(SanatciResmi);
            _context.Sanatcilar.Add(s); await _context.SaveChangesAsync(); 
            return RedirectToAction("Sanatcilar");
        }
        return View(s);
    }

    [HttpGet] public IActionResult SanatciDuzenle(int id) => View(_context.Sanatcilar.Find(id));

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> SanatciDuzenle(Sanatci s, IFormFile? SanatciResmi) {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            var mevcut = await _context.Sanatcilar.AsNoTracking().FirstOrDefaultAsync(x => x.Id == s.Id);
            var yeniResim = await ResimKaydet(SanatciResmi);
            s.Resim = yeniResim ?? mevcut?.Resim;

            _context.Update(s); await _context.SaveChangesAsync(); 
            return RedirectToAction("Sanatcilar");
        }
        return View(s);
    }

    [HttpPost] public async Task<IActionResult> SanatciSil(int id) { 
        var s = _context.Sanatcilar.Find(id); 
        if (s != null) { _context.Sanatcilar.Remove(s); await _context.SaveChangesAsync(); }
        return RedirectToAction("Sanatcilar"); 
    }

    // ==========================================
    // 4. SERGİ YÖNETİMİ
    // ==========================================
    public IActionResult Sergiler() => View(_context.Sergiler.ToList());
    
    [HttpGet] public IActionResult SergiEkle() => View();

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> SergiEkle(Sergi s, IFormFile? SergiResmi) {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            s.Resim = await ResimKaydet(SergiResmi);
            _context.Sergiler.Add(s); await _context.SaveChangesAsync(); 
            return RedirectToAction("Sergiler");
        }
        return View(s);
    }

    [HttpGet] public IActionResult SergiDuzenle(int id) => View(_context.Sergiler.Find(id));

    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> SergiDuzenle(Sergi s, IFormFile? SergiResmi) {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            var mevcut = await _context.Sergiler.AsNoTracking().FirstOrDefaultAsync(x => x.Id == s.Id);
            var yeniResim = await ResimKaydet(SergiResmi);
            s.Resim = yeniResim ?? mevcut?.Resim;

            _context.Update(s); await _context.SaveChangesAsync(); 
            return RedirectToAction("Sergiler");
        }
        return View(s);
    }

    [HttpPost] public async Task<IActionResult> SergiSil(int id) { 
        var sergi = _context.Sergiler.Find(id); 
        if (sergi != null) { _context.Sergiler.Remove(sergi); await _context.SaveChangesAsync(); }
        return RedirectToAction("Sergiler"); 
    }

    // ==========================================
    // 5. EĞİTİM YÖNETİMİ - 
    // ==========================================
    public IActionResult Egitimler()
    {
        // Eğer admin değilse Account/Login sayfasına yönlendirir
        if (!IsAdmin()) return RedirectToAction("Login", "Account", new { tip = "admin" });
        
        var egitimler = _context.Egitimler.ToList();
        return View(egitimler);
    }

    [HttpGet] 
    public IActionResult EgitimEkle() 
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account", new { tip = "admin" });
        return View(); 
    }

    [HttpPost] 
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EgitimEkle(Egitim e, IFormFile? EgitimResmi) 
    {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            e.Resim = await ResimKaydet(EgitimResmi);
            _context.Egitimler.Add(e); 
            await _context.SaveChangesAsync(); 
            return RedirectToAction("Egitimler");
        }
        return View(e);
    }
    
    [HttpGet] 
    public IActionResult EgitimDuzenle(int id) 
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account", new { tip = "admin" });
        var egitim = _context.Egitimler.Find(id);
        if (egitim == null) return NotFound();
        return View(egitim); 
    }

    [HttpPost] 
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EgitimDuzenle(Egitim e, IFormFile? EgitimResmi) 
    {
        ModelState.Remove("Resim");
        if (ModelState.IsValid) {
            var mevcut = await _context.Egitimler.AsNoTracking().FirstOrDefaultAsync(x => x.Id == e.Id);
            var yeniResim = await ResimKaydet(EgitimResmi);
            e.Resim = yeniResim ?? mevcut?.Resim;

            _context.Update(e); 
            await _context.SaveChangesAsync(); 
            return RedirectToAction("Egitimler");
        }
        return View(e);
    }

    [HttpPost] 
    public async Task<IActionResult> EgitimSil(int id) 
    { 
        if (!IsAdmin()) return RedirectToAction("Login", "Account", new { tip = "admin" });
        var e = _context.Egitimler.Find(id); 
        if (e != null) { 
            _context.Egitimler.Remove(e); 
            await _context.SaveChangesAsync(); 
        }
        return RedirectToAction("Egitimler"); 
    }}