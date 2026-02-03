using System.ComponentModel.DataAnnotations;

namespace StokTakip.Models;

public class StokHareket
{
    public int Id { get; set; }

    public int UrunId { get; set; }
    public Urun? Urun { get; set; }

    [Range(1, 999999999)]
    public int Miktar { get; set; }

    [Required]
    [StringLength(10)]
    public string Tip { get; set; } = "Giris";

    public DateTime Tarih { get; set; } = DateTime.Now;

    [StringLength(250)]
    public string? Aciklama { get; set; }
}
