using System.ComponentModel.DataAnnotations;

namespace VMotors.Models;

/// <summary>Galeriden araç satın alan müşteri.</summary>
public class Musteri
{
    public int Id { get; set; }

    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad soyad 3-60 karakter olmalıdır.")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "Telefon")]
    [Required(ErrorMessage = "Telefon zorunludur.")]
    [RegularExpression(@"^[0-9 +()\-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz (en az 10 rakam).")]
    public string Telefon { get; set; } = "";

    [Display(Name = "E-posta")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Şehir")]
    [StringLength(40)]
    public string? Sehir { get; set; }

    [Display(Name = "Adres")]
    [StringLength(250, ErrorMessage = "Adres en fazla 250 karakter olabilir.")]
    public string? Adres { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // Bir müşterinin birden çok satışı olabilir (1 - N ilişki)
    public List<Satis> Satislar { get; set; } = new();
}
