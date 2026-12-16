using System.Globalization;
using System.Text.RegularExpressions;

namespace VMotors.Helpers;

/// <summary>
/// Listelerdeki arama kutusu için ortak kontrol. SQLite'ın LIKE komutu büyük/küçük harfi
/// sadece İngilizce harflerde eşler ("şahin" yazınca "Şahin" bulunmaz). Bu yüzden aramayı
/// C# tarafında Türkçe kurallarla yapıyoruz. Kayıt sayısı az olduğu için bu yöntem yeterince hızlı.
/// </summary>
public static class Arama
{
    private static readonly CultureInfo Turkce = new("tr-TR");

    /// <summary>
    /// Aranan metindeki her kelime, verilen alanların birinde geçiyorsa true döner.
    /// Örnek: "ferrari 296" → "Ferrari" markada, "296" modelde geçtiği için Ferrari 296 GTB bulunur.
    /// </summary>
    public static bool Uyuyor(string? aranan, params string?[] alanlar)
    {
        var kelimeler = Sade(aranan).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (kelimeler.Length == 0)
        {
            return true; // arama boşsa her kayıt uyar
        }

        var metin = Sade(string.Join(" ", alanlar.Where(a => !string.IsNullOrWhiteSpace(a))));
        return kelimeler.All(kelime => metin.Contains(kelime));
    }

    /// <summary>Türkçe küçük harfe çevirir (Ş→ş, İ→i), ı ile i'yi eşler ve fazla boşlukları siler.</summary>
    private static string Sade(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return "";
        }
        var kucuk = metin.Trim().ToLower(Turkce).Replace('ı', 'i');
        return Regex.Replace(kucuk, @"\s+", " ");
    }
}
