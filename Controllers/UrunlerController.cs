using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class UrunlerController : Controller
{
    private readonly AppDbContext _context;

    public UrunlerController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _context.Urunler
            .Include(x => x.Kategori)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(x => x.Ad.Contains(q));
        }

        var list = await query
            .OrderBy(x => x.Ad)
            .ToListAsync();

        ViewData["q"] = q;
        return View(list);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var urun = await _context.Urunler
            .Include(x => x.Kategori)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (urun is null) return NotFound();

        return View(urun);
    }

    public async Task<IActionResult> Create(int? kategoriId)
    {
        await FillKategoriler(kategoriId);
        var urun = new Urun();
        if (kategoriId.HasValue)
        {
            urun.KategoriId = kategoriId.Value;
        }
        return View(urun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Ad,KategoriId,Fiyat,StokMiktari")] Urun urun)
    {
        if (!ModelState.IsValid)
        {
            await FillKategoriler(urun.KategoriId);
            return View(urun);
        }

        _context.Add(urun);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var urun = await _context.Urunler.FindAsync(id);
        if (urun is null) return NotFound();

        await FillKategoriler(urun.KategoriId);
        return View(urun);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,KategoriId,Fiyat,StokMiktari")] Urun urun)
    {
        if (id != urun.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            await FillKategoriler(urun.KategoriId);
            return View(urun);
        }

        try
        {
            _context.Update(urun);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await UrunExists(urun.Id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var urun = await _context.Urunler
            .Include(x => x.Kategori)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (urun is null) return NotFound();

        return View(urun);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var urun = await _context.Urunler.FindAsync(id);
        if (urun is null) return RedirectToAction(nameof(Index));

        var hareketVarMi = await _context.StokHareketleri.AnyAsync(x => x.UrunId == id);
        if (hareketVarMi)
        {
            var urunView = await _context.Urunler.Include(x => x.Kategori).FirstAsync(x => x.Id == id);
            ModelState.AddModelError(string.Empty, "Bu ürüne ait stok hareketi olduğu için silinemez.");
            return View("Delete", urunView);
        }

        _context.Urunler.Remove(urun);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> UrunExists(int id)
    {
        return _context.Urunler.AnyAsync(e => e.Id == id);
    }

    private async Task FillKategoriler(int? selected = null)
    {
        var list = await _context.Kategoriler
            .OrderBy(x => x.Ad)
            .ToListAsync();

        ViewData["KategoriId"] = new SelectList(list, "Id", "Ad", selected);
    }
}
