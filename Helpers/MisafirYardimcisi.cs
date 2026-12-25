using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using VMotors.Data;
using VMotors.Models;

namespace VMotors.Helpers;

/// <summary>
/// Giriş yapmadan siteyi kullanmak isteyen ziyaretçiler için "misafir kullanıcı".
/// Ziyaretçi kullanıcıya ait bir sayfaya (Panelim, Taleplerim, talep formu) gidince
/// giriş ekranı yerine onun için otomatik bir Kullanıcı hesabı açılır ve oturumu başlatılır.
/// Talepleri veritabanında saklanır; isterse daha sonra Kayıt Ol ile kalıcı hesaba çevirir.
/// </summary>
public static class MisafirYardimcisi
{
    /// <summary>Misafir hesaplarının e-posta adresleri bu alan adıyla biter.</summary>
    public const string EpostaAlani = "@misafir.vmotors";

    /// <summary>Giriş ekranı yerine misafir hesabı açılabilecek sayfalar (kullanıcı tarafı).</summary>
    private static readonly string[] MisafireAcikYollar = { "/Taleplerim", "/Home/Panelim", "/Hesap/Profil" };

    public static bool MisafirMi(string? email) =>
        email != null && email.EndsWith(EpostaAlani, StringComparison.OrdinalIgnoreCase);

    public static bool MisafirMi(ClaimsPrincipal kullanici) =>
        MisafirMi(kullanici.FindFirstValue(ClaimTypes.Email));

    /// <summary>Bu adres için giriş ekranı yerine misafir hesabı açılabilir mi?</summary>
    public static bool MisafireUygun(HttpRequest istek)
    {
        if (!HttpMethods.IsGet(istek.Method)) return false;
        var yol = istek.Path.Value ?? "";
        if (!MisafireAcikYollar.Any(y => yol.StartsWith(y, StringComparison.OrdinalIgnoreCase))) return false;

        // Arama motoru botları için hesap açılmasın.
        var tarayici = istek.Headers.UserAgent.ToString();
        return !tarayici.Contains("bot", StringComparison.OrdinalIgnoreCase)
            && !tarayici.Contains("spider", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Yeni bir misafir kullanıcı oluşturur ve 1 yıl geçerli oturum açar.</summary>
    public static async Task OlusturVeOturumAcAsync(HttpContext baglam, VMotorsContext db)
    {
        var kod = Guid.NewGuid().ToString("N")[..10];
        var kullanici = new Kullanici
        {
            AdSoyad = "Misafir Kullanıcı",
            Email = $"misafir-{kod}{EpostaAlani}",
            SifreHash = SifreYardimcisi.Hashle(Guid.NewGuid().ToString("N")), // kimsenin bilmediği rastgele şifre
            Rol = Roller.Kullanici
        };
        db.Kullanicilar.Add(kullanici);
        await db.SaveChangesAsync();

        await OturumAcAsync(baglam, kullanici, kalici: true);
    }

    /// <summary>HesapController'daki giriş ile aynı bilgileri (Id, ad, e-posta, rol) çereze yazar.</summary>
    public static Task OturumAcAsync(HttpContext baglam, Kullanici kullanici, bool kalici)
    {
        var bilgiler = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.AdSoyad),
            new(ClaimTypes.Email, kullanici.Email),
            new(ClaimTypes.Role, kullanici.Rol)
        };
        var kimlik = new ClaimsIdentity(bilgiler, CookieAuthenticationDefaults.AuthenticationScheme);
        var ozellikler = new AuthenticationProperties { IsPersistent = kalici };
        if (kalici && MisafirMi(kullanici.Email))
        {
            ozellikler.ExpiresUtc = DateTimeOffset.UtcNow.AddYears(1); // misafir aynı tarayıcıyla döndüğünde talepleri dursun
        }
        return baglam.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(kimlik), ozellikler);
    }
}
