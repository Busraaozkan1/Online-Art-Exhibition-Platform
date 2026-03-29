using Microsoft.EntityFrameworkCore;
using SanatGalerisi.Data;
using SanatGalerisi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVİS KAYITLARI ---
builder.Services.AddControllersWithViews();

builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30); 
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// --- 2. VERİTABANI VE ÖRNEK VERİ (SEED DATA) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate(); 

        // 1. KATEGORİLER
        if (!context.Kategoriler.Any())
        {
            context.Kategoriler.AddRange(
                new Kategori { Ad = "Rönesans Dönemi", Resim = "1..png", Aciklama = "15. ve 16. yüzyıl." },
                new Kategori { Ad = "Modern Sanat", Resim = "3..webp", Aciklama = "20. yüzyıl." }
            );
            context.SaveChanges();
        }

        // 2. SANATÇILAR
        if (!context.Sanatcilar.Any())
        {
            context.Sanatcilar.AddRange(
                new Sanatci { Ad = "Leonardo da Vinci", Brans = "Ressam", Resim = "leonardo.jpg" },
                new Sanatci { Ad = "Vincent van Gogh", Brans = "Ressam", Resim = "vincent.jpg" }
            );
            context.SaveChanges();
        }

        // 3. ESERLER
        if (!context.Eserler.Any())
        {
            var sanatci = context.Sanatcilar.FirstOrDefault(s => s.Ad == "Leonardo da Vinci");
            var kategori = context.Kategoriler.FirstOrDefault(k => k.Ad == "Rönesans Dönemi");

            if(sanatci != null && kategori != null)
            {
                context.Eserler.Add(new Eser { 
                    Ad = "Mona Lisa", 
                    YapimYili = 1503, 
                    Resim = "b.jpeg", 
                    KategoriId = kategori.Id, 
                    SanatciId = sanatci.Id 
                });
                context.SaveChanges();
            }
        }

        // 4. SERGİLER (Hatalı olan Aciklama kısımları temizlendi)
        if (!context.Sergiler.Any())
        {
            context.Sergiler.AddRange(
                new Sergi { Baslik = "LittleBig Sergi", BaslangicTarihi = DateTime.Now, BitisTarihi = DateTime.Now.AddDays(4), BiletFiyati = 150, Konum = "Salon A", AktifMi = true },
                new Sergi { Baslik = "Flowerion Sergi", BaslangicTarihi = new DateTime(2026, 1, 2), BitisTarihi = new DateTime(2026, 1, 8), BiletFiyati = 750, Konum = "Salon B", AktifMi = true },
                new Sergi { Baslik = "Modern Sanat Esintisi", BaslangicTarihi = new DateTime(2026, 1, 10), BitisTarihi = new DateTime(2026, 1, 15), BiletFiyati = 100, Konum = "Salon C", AktifMi = true },
                new Sergi { Baslik = "Dijital Dönüşüm", BaslangicTarihi = new DateTime(2026, 1, 20), BitisTarihi = new DateTime(2026, 1, 22), BiletFiyati = 290, Konum = "Online Galeri", AktifMi = true },
                new Sergi { Baslik = "Hafta Sonu Atölyesi", BaslangicTarihi = new DateTime(2026, 1, 25), BitisTarihi = new DateTime(2026, 1, 25), BiletFiyati = 560, Konum = "Atölye Katı", AktifMi = true }
            );
            context.SaveChanges();
        }

        // 5. ADMİN
        if (!context.Kullanicilar.Any())
        {
            context.Kullanicilar.Add(new Kullanici { 
                KullaniciAdi = "admin", 
                Email = "admin@galeri.com", 
                Sifre = "1234",
                Rol = "Admin" 
            });
            context.SaveChanges();
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Veritabanı hatası!");
    }
}

// --- 3. MIDDLEWARE ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession(); 
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();