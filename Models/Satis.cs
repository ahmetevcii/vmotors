using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VMotors.Models;

/// <summary>Bir aracın bir müşteriye satılması.</summary>
public class Satis
{
    public int Id { get; set; }

    [Display(Name = "Araç")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir araç seçiniz.")]
    public int AracId { get; set; }

    [Display(Name = "Müşteri")]
    [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir müşteri seçiniz.")]
    public int MusteriId { get; set; }

    [Display(Name = "Satış Tarihi")]
    [DataType(DataType.Date)]
    public DateTime SatisTarihi { get; set; } = DateTime.Today;

    [Display(Name = "Satış Tutarı")]
    [Range(1, 1_000_000_000, ErrorMessage = "Satış tutarı 0'dan büyük olmalıdır.")]
    public decimal SatisTutari { get; set; }

    [Display(Name = "Ödeme Tipi")]
    [Required(ErrorMessage = "Ödeme tipi seçiniz.")]
    public string OdemeTipi { get; set; } = "";

    [Display(Name = "Notlar")]
    [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
    public string? Notlar { get; set; }

    // İlişkiler (yabancı anahtarların gösterdiği kayıtlar)
    public Arac? Arac { get; set; }
    public Musteri? Musteri { get; set; }

    /// <summary>Satış kârı = Satış tutarı - Aracın alış fiyatı. Veritabanında tutulmaz, hesaplanır.</summary>
    [NotMapped]
    public decimal Kar => Arac == null ? 0 : SatisTutari - Arac.AlisFiyati;
}
