using System.Globalization;
using VMotors.Data;
using VMotors.Models;

namespace VMotors.Helpers;

/// <summary>Admine bildirim eklemek için ortak metot. Talep ve kayıt işlemleri bunu çağırır.</summary>
public static class BildirimYardimcisi
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    /// <summary>
    /// Bildirimi veritabanına eklenecekler listesine koyar. SaveChangesAsync çağıran metotta,
    /// asıl işlemle birlikte yapılır: işlem kaydedilemezse bildirim de oluşmaz.
    /// </summary>
    public static void Ekle(VMotorsContext db, string tur, string mesaj, string? baglanti)
    {
        db.Bildirimler.Add(new Bildirim
        {
            Tur = tur,
            Mesaj = mesaj,
            Baglanti = baglanti,
            Tarih = DateTime.Now
        });
    }

    /// <summary>"Satın Alma" → "satın alma" (Türkçe küçük harf; I → ı doğru çevrilir).</summary>
    public static string KucukHarf(string metin) => metin.ToLower(Turkce);
}
