using Microsoft.EntityFrameworkCore;
using StokTakip.Models;

namespace StokTakip.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<StokHareket> StokHareketleri => Set<StokHareket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kategori>()
            .HasMany(x => x.Urunler)
            .WithOne(x => x.Kategori)
            .HasForeignKey(x => x.KategoriId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Urun>()
            .HasMany(x => x.StokHareketleri)
            .WithOne(x => x.Urun)
            .HasForeignKey(x => x.UrunId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Urun>()
            .Property(x => x.Fiyat)
            .HasPrecision(18, 2);
    }
}
