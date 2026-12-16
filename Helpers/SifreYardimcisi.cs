using Microsoft.AspNetCore.Identity;
using VMotors.Models;

namespace VMotors.Helpers;

/// <summary>
/// Şifreler veritabanında açık halde tutulmaz. ASP.NET'in hazır PasswordHasher sınıfı ile
/// geri çevrilemeyen bir özet (hash) üretilir; girişte yazılan şifre bu özetle karşılaştırılır.
/// </summary>
public static class SifreYardimcisi
{
    private static readonly PasswordHasher<Kullanici> Hasher = new();

    public static string Hashle(string sifre)
    {
        return Hasher.HashPassword(new Kullanici(), sifre);
    }

    public static bool Dogrula(string hash, string girilenSifre)
    {
        var sonuc = Hasher.VerifyHashedPassword(new Kullanici(), hash, girilenSifre);
        return sonuc != PasswordVerificationResult.Failed;
    }
}
