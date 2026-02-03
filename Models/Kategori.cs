using System.ComponentModel.DataAnnotations;

namespace StokTakip.Models;

public class Kategori
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();
}
