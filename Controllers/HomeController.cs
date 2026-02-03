using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.ToplamKategori = await _context.Kategoriler.CountAsync();
        ViewBag.ToplamUrun = await _context.Urunler.CountAsync();
        ViewBag.ToplamStok = await _context.Urunler.SumAsync(x => x.StokMiktari);
        ViewBag.BugunkuHareket = await _context.StokHareketleri.CountAsync(x => x.Tarih.Date == DateTime.Today);

        ViewBag.DusukStokUrunler = await _context.Urunler
            .Include(x => x.Kategori)
            .Where(x => x.StokMiktari <= 10)
            .OrderBy(x => x.StokMiktari)
            .Take(5)
            .ToListAsync();

        ViewBag.SonHareketler = await _context.StokHareketleri
            .Include(x => x.Urun)
            .OrderByDescending(x => x.Tarih)
            .ThenByDescending(x => x.Id)
            .Take(5)
            .ToListAsync();

        ViewBag.EnCokSatanlar = await _context.StokHareketleri
            .Where(x => x.Tip == "Cikis")
            .GroupBy(x => x.UrunId)
            .Select(g => new { UrunId = g.Key, ToplamCikis = g.Sum(x => x.Miktar) })
            .OrderByDescending(x => x.ToplamCikis)
            .Take(5)
            .Join(_context.Urunler, x => x.UrunId, u => u.Id, (x, u) => new { u.Ad, x.ToplamCikis })
            .ToListAsync();

        ViewBag.KategoriDagilimi = await _context.Kategoriler
            .Select(k => new { k.Ad, UrunSayisi = k.Urunler.Count })
            .ToListAsync();

        ViewBag.TumUrunler = await _context.Urunler
            .Include(x => x.Kategori)
            .OrderBy(x => x.Ad)
            .Take(5)
            .ToListAsync();

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
