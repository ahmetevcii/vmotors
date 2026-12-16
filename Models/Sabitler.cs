namespace VMotors.Models;

/// <summary>Formlardaki açılır listelerde (select) kullanılan sabit seçenekler.</summary>
public static class Sabitler
{
    public static readonly string[] YakitTipleri = { "Benzin", "Dizel", "LPG", "Hibrit", "Elektrik" };
    public static readonly string[] VitesTipleri = { "Manuel", "Otomatik", "Yarı Otomatik" };
    public static readonly string[] OdemeTipleri = { "Nakit", "Havale / EFT", "Kredi", "Kredi Kartı", "Takas" };
    public static readonly string[] TalepTipleri = { "Test Sürüşü", "Satın Alma", "Fiyat Teklifi" };

    public const string TestSurusu = "Test Sürüşü";
    public const string SatinAlma = "Satın Alma";
}
