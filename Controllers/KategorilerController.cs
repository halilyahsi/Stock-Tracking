using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StokTakip.Data;
using StokTakip.Models;

namespace StokTakip.Controllers;

public class KategorilerController : Controller
{
    private readonly AppDbContext _context;

    public KategorilerController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var list = await _context.Kategoriler
            .OrderBy(x => x.Ad)
            .ToListAsync();

        return View(list);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var kategori = await _context.Kategoriler
            .Include(x => x.Urunler)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (kategori is null) return NotFound();

        return View(kategori);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Ad")] Kategori kategori)
    {
        if (!ModelState.IsValid) return View(kategori);

        _context.Add(kategori);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori is null) return NotFound();

        return View(kategori);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad")] Kategori kategori)
    {
        if (id != kategori.Id) return NotFound();
        if (!ModelState.IsValid) return View(kategori);

        try
        {
            _context.Update(kategori);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await KategoriExists(kategori.Id)) return NotFound();
            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var kategori = await _context.Kategoriler
            .FirstOrDefaultAsync(m => m.Id == id);

        if (kategori is null) return NotFound();

        return View(kategori);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori is null) return RedirectToAction(nameof(Index));

        var urunVarMi = await _context.Urunler.AnyAsync(x => x.KategoriId == id);
        if (urunVarMi)
        {
            ModelState.AddModelError(string.Empty, "Bu kategoriye bağlı ürün olduğu için silinemez.");
            return View("Delete", kategori);
        }

        _context.Kategoriler.Remove(kategori);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> KategoriExists(int id)
    {
        return _context.Kategoriler.AnyAsync(e => e.Id == id);
    }
}
