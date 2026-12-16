using System.ComponentModel.DataAnnotations;

namespace VMotors.Models;

public enum TalepDurumu
{
    [Display(Name = "Beklemede")] Beklemede = 0,
    [Display(Name = "Onaylandı")] Onaylandi = 1,
    [Display(Name = "Reddedildi")] Reddedildi = 2,
    [Display(Name = "İptal Edildi")] Iptal = 3
}

/// <summary>Kullanıcının bir araç için oluşturduğu başvuru (test sürüşü, satın alma, fiyat teklifi).</summary>
public class Talep
{
    public int Id { get; set; }

    public int AracId { get; set; }
    public int KullaniciId { get; set; }

    [Required, StringLength(30)]
    public string TalepTipi { get; set; } = "";

    public DateTime? IstenenTarih { get; set; }

    [StringLength(500)]
    public string? Mesaj { get; set; }

    public TalepDurumu Durum { get; set; } = TalepDurumu.Beklemede;

    [StringLength(500)]
    public string? AdminNotu { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    // İlişkiler
    public Arac? Arac { get; set; }
    public Kullanici? Kullanici { get; set; }
}
