using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>
/// Sitenin araç vitrini (kart yapısı). Giriş yapmadan da görülebilir; talep oluşturmak için
/// kayıt olmak gerekir. Burada ekleme / silme / güncelleme yoktur ve alış fiyatı gösterilmez.
/// </summary>
[AllowAnonymous]
public class GaleriController : Controller
{
    private readonly VMotorsContext _db;

    public GaleriController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Galeri
    public async Task<IActionResult> Index(string? arama, string? yakit, string? vites, decimal? minFiyat, decimal? maxFiyat, string? sirala)
    {
        // Satılmış araçlar vitrinde gösterilmez.
        var sorgu = _db.Araclar.AsNoTracking().Where(a => a.Durum != AracDurumu.Satildi);

        if (!string.IsNullOrEmpty(yakit))
        {
            sorgu = sorgu.Where(a => a.YakitTipi == yakit);
        }
        if (!string.IsNullOrEmpty(vites))
        {
            sorgu = sorgu.Where(a => a.VitesTipi == vites);
        }

        var araclar = await sorgu.ToListAsync();

        // Arama: marka ya da modelde (Türkçe harf kurallarıyla, Helpers/Arama.cs)
        if (!string.IsNullOrWhiteSpace(arama))
        {
            araclar = araclar.Where(a => Arama.Uyuyor(arama, a.Marka, a.ModelAdi)).ToList();
        }
        araclar = AraclarController.FiyatFiltreleVeSirala(araclar, minFiyat, maxFiyat, sirala);

        return View(new AracListeViewModel
        {
            Araclar = araclar,
            Arama = arama,
            Yakit = yakit,
            Vites = vites,
            MinFiyat = minFiyat,
            MaxFiyat = maxFiyat,
            Sirala = sirala
        });
    }

    // GET: /Galeri/Detay/5
    public async Task<IActionResult> Detay(int id)
    {
        var arac = await _db.Araclar.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (arac == null)
        {
            return NotFound();
        }

        // Kullanıcının bu araç için bekleyen talebi var mı? (Varsa tekrar talep butonu gösterilmez.)
        var kullaniciId = User.KullaniciId();
        ViewBag.BekleyenTalepVar = await _db.Talepler.AnyAsync(t =>
            t.AracId == id && t.KullaniciId == kullaniciId && t.Durum == TalepDurumu.Beklemede);

        return View(arac);
    }
}
