using System.ComponentModel.DataAnnotations;

namespace PersonelYonetim.Models;

public class Personel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur")]
    public string Ad { get; set; } = default!;

    [Required(ErrorMessage = "Soyad zorunludur")]
    public string Soyad { get; set; } = default!;

    [EmailAddress(ErrorMessage = "Geçerli bir email giriniz")]
    public string? Email { get; set; }

    
    public string? Departman { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Maaş 0'dan küçük olamaz.")]
    public decimal? Maas { get; set; }

   public DateTime OlusturulmaTarihi { get; set; }
}