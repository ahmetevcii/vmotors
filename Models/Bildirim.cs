using System.ComponentModel.DataAnnotations;

namespace VMotors.Models;

/// <summary>
/// Kullanıcı bir işlem yaptığında (talep oluşturma, güncelleme, iptal, silme, kayıt olma)
/// admine giden bildirim. Admin sayfalarında sağ altta kutucuk olarak çıkar.
/// </summary>
public class Bildirim
{
    public int Id { get; set; }

    // Kısa başlık: "Yeni talep", "Talep iptal edildi", "Yeni üye" gibi
    [Required, StringLength(40)]
    public string Tur { get; set; } = "";

    [Required, StringLength(300)]
    public string Mesaj { get; set; } = "";

    // Bildirime tıklanınca gidilecek sayfa (ör. /Talepler?durum=Beklemede)
    [StringLength(200)]
    public string? Baglanti { get; set; }

    public bool Okundu { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;
}
