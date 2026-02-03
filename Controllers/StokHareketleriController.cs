using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class StokHareketleriController : Controller
{
    private readonly AppDbContext _context;

    public StokHareketleriController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? urunId)
    {
        var query = _context.StokHareketleri
            .Include(x => x.Urun)
            .ThenInclude(x => x!.Kategori)
            .AsQueryable();

        if (urunId is not null)
        {
            query = query.Where(x => x.UrunId == urunId);
        }

        var list = await query
            .OrderByDescending(x => x.Tarih)
            .ThenByDescending(x => x.Id)
            .ToListAsync();

        await FillUrunler(urunId);
        return View(list);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var hareket = await _context.StokHareketleri
            .Include(x => x.Urun)
            .ThenInclude(x => x!.Kategori)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (hareket is null) return NotFound();

        return View(hareket);
    }

    public async Task<IActionResult> Create(int? urunId, string? tip)
    {
        await FillUrunler(urunId);
        var hareket = new StokHareket
        {
            Tip = tip ?? "Giris",
            Tarih = DateTime.Now
        };
        if (urunId.HasValue)
        {
            hareket.UrunId = urunId.Value;
        }
        return View(hareket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,UrunId,Miktar,Tip,Tarih,Aciklama")] StokHareket hareket)
    {
        NormalizeTip(hareket);

        if (!ModelState.IsValid)
        {
            await FillUrunler(hareket.UrunId);
            return View(hareket);
        }

        var urun = await _context.Urunler.FirstOrDefaultAsync(x => x.Id == hareket.UrunId);
        if (urun is null)
        {
            ModelState.AddModelError(nameof(StokHareket.UrunId), "Ürün seçiniz.");
            await FillUrunler(hareket.UrunId);
            return View(hareket);
        }

        if (!TryApplyStockChange(urun, hareket.Tip, hareket.Miktar))
        {
            ModelState.AddModelError(nameof(StokHareket.Miktar), "Stok yetersiz.");
            await FillUrunler(hareket.UrunId);
            return View(hareket);
        }

        _context.StokHareketleri.Add(hareket);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var hareket = await _context.StokHareketleri.FindAsync(id);
        if (hareket is null) return NotFound();

        await FillUrunler(hareket.UrunId);
        return View(hareket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,UrunId,Miktar,Tip,Tarih,Aciklama")] StokHareket hareket)
    {
        if (id != hareket.Id) return NotFound();

        NormalizeTip(hareket);

        var old = await _context.StokHareketleri.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (old is null) return NotFound();

        if (!ModelState.IsValid)
        {
            await FillUrunler(hareket.UrunId);
            return View(hareket);
        }

        var oldUrun = await _context.Urunler.FirstOrDefaultAsync(x => x.Id == old.UrunId);
        if (oldUrun is null) return NotFound();

        RevertStockChange(oldUrun, old.Tip, old.Miktar);

        var newUrun = old.UrunId == hareket.UrunId
            ? oldUrun
            : await _context.Urunler.FirstOrDefaultAsync(x => x.Id == hareket.UrunId);

        if (newUrun is null)
        {
            ApplyStockChange(oldUrun, old.Tip, old.Miktar);
            ModelState.AddModelError(nameof(StokHareket.UrunId), "Ürün seçiniz.");
            await FillUrunler(hareket.UrunId);
            return View(hareket);
        }

        if (!TryApplyStockChange(newUrun, hareket.Tip, hareket.Miktar))
        {
            ApplyStockChange(oldUrun, old.Tip, old.Miktar);
            ModelState.AddModelError(nameof(StokHareket.Miktar), "Stok yetersiz.");
            await FillUrunler(hareket.UrunId);
            return View(hareket);
        }

        _context.Update(hareket);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var hareket = await _context.StokHareketleri
            .Include(x => x.Urun)
            .ThenInclude(x => x!.Kategori)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (hareket is null) return NotFound();

        return View(hareket);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hareket = await _context.StokHareketleri.FirstOrDefaultAsync(x => x.Id == id);
        if (hareket is null) return RedirectToAction(nameof(Index));

        var urun = await _context.Urunler.FirstOrDefaultAsync(x => x.Id == hareket.UrunId);
        if (urun is null) return RedirectToAction(nameof(Index));

        RevertStockChange(urun, hareket.Tip, hareket.Miktar);
        _context.StokHareketleri.Remove(hareket);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task FillUrunler(int? selected = null)
    {
        var list = await _context.Urunler
            .OrderBy(x => x.Ad)
            .Select(x => new { x.Id, Text = x.Ad })
            .ToListAsync();

        ViewData["UrunId"] = new SelectList(list, "Id", "Text", selected);
    }

    private void NormalizeTip(StokHareket hareket)
    {
        if (string.IsNullOrWhiteSpace(hareket.Tip))
        {
            ModelState.AddModelError(nameof(StokHareket.Tip), "Tip seçiniz.");
            return;
        }

        var tip = hareket.Tip.Trim();
        if (!string.Equals(tip, "Giris", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(tip, "Cikis", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(StokHareket.Tip), "Tip Giris veya Cikis olmalıdır.");
            return;
        }

        hareket.Tip = char.ToUpperInvariant(tip[0]) + tip[1..].ToLowerInvariant();
    }

    private static bool TryApplyStockChange(Urun urun, string tip, int miktar)
    {
        if (string.Equals(tip, "Giris", StringComparison.OrdinalIgnoreCase))
        {
            urun.StokMiktari += miktar;
            return true;
        }

        if (string.Equals(tip, "Cikis", StringComparison.OrdinalIgnoreCase))
        {
            if (urun.StokMiktari - miktar < 0) return false;
            urun.StokMiktari -= miktar;
            return true;
        }

        return false;
    }

    private static void ApplyStockChange(Urun urun, string tip, int miktar)
    {
        _ = TryApplyStockChange(urun, tip, miktar);
    }

    private static void RevertStockChange(Urun urun, string tip, int miktar)
    {
        if (string.Equals(tip, "Giris", StringComparison.OrdinalIgnoreCase))
        {
            urun.StokMiktari = Math.Max(0, urun.StokMiktari - miktar);
            return;
        }

        if (string.Equals(tip, "Cikis", StringComparison.OrdinalIgnoreCase))
        {
            urun.StokMiktari += miktar;
        }
    }
}
