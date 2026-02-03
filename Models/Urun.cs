using System.ComponentModel.DataAnnotations;

namespace StokTakip.Models;

public class Urun
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Ad { get; set; } = string.Empty;

    public int KategoriId { get; set; }
    public Kategori? Kategori { get; set; }

    [Range(0, 999999999)]
    public decimal Fiyat { get; set; }

    [Range(0, 999999999)]
    public int StokMiktari { get; set; }

    public ICollection<StokHareket> StokHareketleri { get; set; } = new List<StokHareket>();
}
