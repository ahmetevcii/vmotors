namespace VMotors.Helpers;

/// <summary>
/// Canlı sunucuda veritabanı adresi DATABASE_URL ortam değişkeninden gelir
/// (ör. postgresql://kullanici:sifre@sunucu/vt?sslmode=require). Npgsql bu adresi
/// "Host=...;Username=..." biçiminde ister; burada çeviriyoruz.
/// DATABASE_URL yoksa (bilgisayarda çalışırken) null döner ve SQLite kullanılır.
/// </summary>
public static class VeritabaniYardimcisi
{
    public static string? PostgresBaglantisi(string? adres)
    {
        if (string.IsNullOrWhiteSpace(adres)) return null;
        adres = adres.Trim();

        // Zaten Npgsql biçimindeyse olduğu gibi kullan.
        if (!adres.StartsWith("postgres://") && !adres.StartsWith("postgresql://")) return adres;

        var uri = new Uri(adres);
        var kullanici = uri.UserInfo.Split(':', 2);
        var vt = uri.AbsolutePath.Trim('/');
        var port = uri.Port > 0 ? uri.Port : 5432;

        var baglanti = $"Host={uri.Host};Port={port};Database={vt};" +
                       $"Username={Uri.UnescapeDataString(kullanici[0])};" +
                       $"Password={(kullanici.Length > 1 ? Uri.UnescapeDataString(kullanici[1]) : "")};";

        // Bulut veritabanları (Neon, Render) şifreli bağlantı ister.
        var sorgu = uri.Query.ToLowerInvariant();
        baglanti += sorgu.Contains("sslmode=disable") ? "SSL Mode=Disable;" : "SSL Mode=Require;";
        return baglanti;
    }
}
