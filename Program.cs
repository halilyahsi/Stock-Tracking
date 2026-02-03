using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Kategoriler.Any())
    {
        var kategoriler = new List<Kategori>
        {
            new Kategori { Ad = "Tatlilar" },
            new Kategori { Ad = "Icecekler" },
            new Kategori { Ad = "Yemekler" },
            new Kategori { Ad = "Atistirmalik" },
            new Kategori { Ad = "Kahvaltilik" }
        };
        db.Kategoriler.AddRange(kategoriler);
        db.SaveChanges();

        var urunler = new List<Urun>
        {
            new Urun { Ad = "Baklava", KategoriId = 1, Fiyat = 450, StokMiktari = 25 },
            new Urun { Ad = "Pismaniye", KategoriId = 1, Fiyat = 85, StokMiktari = 40 },
            new Urun { Ad = "Kunefe", KategoriId = 1, Fiyat = 120, StokMiktari = 8 },
            new Urun { Ad = "Elma Suyu", KategoriId = 2, Fiyat = 15, StokMiktari = 200 },
            new Urun { Ad = "Ayran", KategoriId = 2, Fiyat = 10, StokMiktari = 150 },
            new Urun { Ad = "Salep", KategoriId = 2, Fiyat = 35, StokMiktari = 60 },
            new Urun { Ad = "Manti", KategoriId = 3, Fiyat = 180, StokMiktari = 45 },
            new Urun { Ad = "Pierogi", KategoriId = 3, Fiyat = 95, StokMiktari = 5 },
            new Urun { Ad = "Lahmacun", KategoriId = 3, Fiyat = 45, StokMiktari = 80 },
            new Urun { Ad = "Simit", KategoriId = 4, Fiyat = 12, StokMiktari = 100 },
            new Urun { Ad = "Pogaca", KategoriId = 4, Fiyat = 18, StokMiktari = 3 },
            new Urun { Ad = "Bal", KategoriId = 5, Fiyat = 250, StokMiktari = 30 },
            new Urun { Ad = "Kaymak", KategoriId = 5, Fiyat = 120, StokMiktari = 20 }
        };
        db.Urunler.AddRange(urunler);
        db.SaveChanges();

        var hareketler = new List<StokHareket>
        {
            new StokHareket { UrunId = 1, Miktar = 15, Tip = "Giris", Tarih = DateTime.Now.AddDays(-5), Aciklama = "Gaziantep siparisi" },
            new StokHareket { UrunId = 4, Miktar = 100, Tip = "Giris", Tarih = DateTime.Now.AddDays(-4), Aciklama = "Yeni parti" },
            new StokHareket { UrunId = 7, Miktar = 20, Tip = "Cikis", Tarih = DateTime.Now.AddDays(-2), Aciklama = "Restoran siparisi" },
            new StokHareket { UrunId = 3, Miktar = 5, Tip = "Giris", Tarih = DateTime.Now.AddDays(-1), Aciklama = "Hatay usulu" },
            new StokHareket { UrunId = 9, Miktar = 40, Tip = "Cikis", Tarih = DateTime.Now, Aciklama = "Ogle satisi" }
        };
        db.StokHareketleri.AddRange(hareketler);
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.UseStaticFiles();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
