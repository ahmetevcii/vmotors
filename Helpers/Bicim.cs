using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using VMotors.Models;

namespace VMotors.Helpers;

/// <summary>Ekranda gösterim için küçük yardımcı metotlar (para, tarih, durum rozeti...).</summary>
public static class Bicim
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    /// <summary>1250000 → "1.250.000 ₺"</summary>
    public static string Para(decimal tutar) => tutar.ToString("N0", Turkce) + " ₺";

    /// <summary>48000 → "48.000"</summary>
    public static string Sayi(int sayi) => sayi.ToString("N0", Turkce);

    public static string Tarih(DateTime tarih) => tarih.ToString("dd.MM.yyyy");

    public static string Tarih(DateTime? tarih) => tarih.HasValue ? Tarih(tarih.Value) : "-";

    public static string TarihSaat(DateTime tarih) => tarih.ToString("dd.MM.yyyy HH:mm");

    public static string AyAdi(DateTime tarih) => tarih.ToString("MMMM yyyy", Turkce);

    /// <summary>Enum üzerindeki [Display(Name = "...")] yazısını döndürür (Satildi → "Satıldı").</summary>
    public static string GorunenAd(this Enum deger)
    {
        var uye = deger.GetType().GetMember(deger.ToString()).FirstOrDefault();
        var oznitelik = uye?.GetCustomAttribute<DisplayAttribute>();
        return oznitelik?.GetName() ?? deger.ToString();
    }

    /// <summary>Araç durumuna göre Bootstrap rozet (badge) rengi.</summary>
    public static string RozetSinifi(AracDurumu durum) => durum switch
    {
        AracDurumu.Stokta => "text-bg-success",
        AracDurumu.Rezerve => "text-bg-warning",
        _ => "text-bg-secondary"
    };

    /// <summary>Talep durumuna göre Bootstrap rozet (badge) rengi.</summary>
    public static string RozetSinifi(TalepDurumu durum) => durum switch
    {
        TalepDurumu.Beklemede => "text-bg-warning",
        TalepDurumu.Onaylandi => "text-bg-success",
        TalepDurumu.Reddedildi => "text-bg-danger",
        _ => "text-bg-secondary"
    };

    /// <summary>Giriş yapan kullanıcının Id değerini çerezdeki bilgilerden (claim) okur.</summary>
    public static int KullaniciId(this ClaimsPrincipal kullanici)
    {
        var deger = kullanici.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(deger, out var id) ? id : 0;
    }
}
