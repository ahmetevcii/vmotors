using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VMotors.Models;

public enum AracDurumu
{
    [Display(Name = "Stokta")] Stokta = 0,
    [Display(Name = "Rezerve")] Rezerve = 1,
    [Display(Name = "Satıldı")] Satildi = 2
}

/// <summary>Galerideki bir araç.</summary>
public class Arac
{
    public int Id { get; set; }

    [Display(Name = "Marka")]
    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(40, ErrorMessage = "Marka en fazla 40 karakter olabilir.")]
    public string Marka { get; set; } = "";

    [Display(Name = "Model")]
    [Required(ErrorMessage = "Model zorunludur.")]
    [StringLength(60, ErrorMessage = "Model en fazla 60 karakter olabilir.")]
    public string ModelAdi { get; set; } = "";

    [Display(Name = "Model Yılı")]
    [Range(1950, 2100, ErrorMessage = "Model yılı 1950 ile 2100 arasında olmalıdır.")]
    public int Yil { get; set; } = DateTime.Today.Year;

    [Display(Name = "Kilometre")]
    [Range(0, 2_000_000, ErrorMessage = "Kilometre 0 ile 2.000.000 arasında olmalıdır.")]
    public int Kilometre { get; set; }

    [Display(Name = "Yakıt Tipi")]
    [Required(ErrorMessage = "Yakıt tipi seçiniz.")]
    public string YakitTipi { get; set; } = "";

    [Display(Name = "Vites Tipi")]
    [Required(ErrorMessage = "Vites tipi seçiniz.")]
    public string VitesTipi { get; set; } = "";

    [Display(Name = "Renk")]
    [Required(ErrorMessage = "Renk zorunludur.")]
    [StringLength(30)]
    public string Renk { get; set; } = "";

    [Display(Name = "Plaka")]
    [StringLength(15, ErrorMessage = "Plaka en fazla 15 karakter olabilir.")]
    public string? Plaka { get; set; }

    [Display(Name = "Alış Fiyatı")]
    [Range(1, 1_000_000_000, ErrorMessage = "Alış fiyatı 0'dan büyük olmalıdır.")]
    public decimal AlisFiyati { get; set; }

    [Display(Name = "Satış Fiyatı")]
    [Range(1, 1_000_000_000, ErrorMessage = "Satış fiyatı 0'dan büyük olmalıdır.")]
    public decimal SatisFiyati { get; set; }

    [Display(Name = "Durum")]
    public AracDurumu Durum { get; set; } = AracDurumu.Stokta;

    [Display(Name = "Resim Adresi (URL)")]
    [StringLength(500)]
    public string? ResimUrl { get; set; }

    [Display(Name = "Açıklama")]
    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    public string? Aciklama { get; set; }

    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

    // İlişkiler
    public List<Satis> Satislar { get; set; } = new();
    public List<Talep> Talepler { get; set; } = new();

    /// <summary>Veritabanında tutulmaz; listelerde "BMW 320i (2021)" gibi göstermek için.</summary>
    [NotMapped]
    public string Baslik => $"{Marka} {ModelAdi} ({Yil})";

    /// <summary>Liste fiyatından satılırsa beklenen kâr.</summary>
    [NotMapped]
    public decimal BeklenenKar => SatisFiyati - AlisFiyati;
}
