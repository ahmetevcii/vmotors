using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Müşteri yönetimi (CRUD). Sadece Admin rolü girebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class MusterilerController : Controller
{
    private readonly VMotorsContext _db;

    public MusterilerController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Musteriler?arama=...
    public async Task<IActionResult> Index(string? arama)
    {
        var musteriler = await _db.Musteriler.AsNoTracking()
            .Include(m => m.Satislar)
            .OrderBy(m => m.AdSoyad)
            .ToListAsync();

        // Arama: ad, telefon, e-posta ya da şehirde (Türkçe harf kurallarıyla: "şahin" → "Şahin")
        if (!string.IsNullOrWhiteSpace(arama))
        {
            musteriler = musteriler.Where(m => Arama.Uyuyor(arama, m.AdSoyad, m.Telefon, m.Email, m.Sehir)).ToList();
        }

        ViewBag.Arama = arama;
        return View(musteriler);
    }

    // GET: /Musteriler/Detay/5  → müşteri bilgisi + satın aldığı araçlar
    public async Task<IActionResult> Detay(int id)
    {
        var musteri = await _db.Musteriler.AsNoTracking()
            .Include(m => m.Satislar).ThenInclude(s => s.Arac)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (musteri == null)
        {
            return NotFound();
        }
        return View(musteri);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new Musteri());
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(Musteri form)
    {
        await TelefonKontrol(form);
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var musteri = new Musteri { KayitTarihi = DateTime.Now };
        FormuKopyala(form, musteri);

        _db.Musteriler.Add(musteri);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{musteri.AdSoyad} müşteri olarak eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var musteri = await _db.Musteriler.FindAsync(id);
        if (musteri == null)
        {
            return NotFound();
        }
        return View(musteri);
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, Musteri form)
    {
        var musteri = await _db.Musteriler.FindAsync(id);
        if (musteri == null)
        {
            return NotFound();
        }

        await TelefonKontrol(form, id);
        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        FormuKopyala(form, musteri);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{musteri.AdSoyad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var musteri = await _db.Musteriler.FindAsync(id);
        if (musteri == null)
        {
            return NotFound();
        }

        if (await _db.Satislar.AnyAsync(s => s.MusteriId == id))
        {
            TempData["Hata"] = $"{musteri.AdSoyad} silinemedi: bu müşteriye ait satış kaydı var. Önce satış kaydını silin.";
            return RedirectToAction(nameof(Index));
        }

        _db.Musteriler.Remove(musteri);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{musteri.AdSoyad} silindi.";
        return RedirectToAction(nameof(Index));
    }

    private static void FormuKopyala(Musteri form, Musteri hedef)
    {
        hedef.AdSoyad = form.AdSoyad.Trim();
        hedef.Telefon = form.Telefon.Trim();
        hedef.Email = string.IsNullOrWhiteSpace(form.Email) ? null : form.Email.Trim().ToLowerInvariant();
        hedef.Sehir = string.IsNullOrWhiteSpace(form.Sehir) ? null : form.Sehir.Trim();
        hedef.Adres = string.IsNullOrWhiteSpace(form.Adres) ? null : form.Adres.Trim();
    }

    /// <summary>Aynı telefon numarasıyla ikinci müşteri kaydı açılmasın (boşluk ve tireler fark etmez).</summary>
    private async Task TelefonKontrol(Musteri form, int id = 0)
    {
        var yeni = SadeceRakam(form.Telefon);
        if (yeni.Length == 0)
        {
            return;
        }
        var telefonlar = await _db.Musteriler.AsNoTracking()
            .Where(m => m.Id != id)
            .Select(m => m.Telefon)
            .ToListAsync();
        if (telefonlar.Any(t => SadeceRakam(t) == yeni))
        {
            ModelState.AddModelError(nameof(Musteri.Telefon), "Bu telefon numarasıyla kayıtlı bir müşteri zaten var.");
        }
    }

    private static string SadeceRakam(string? metin) => new string((metin ?? "").Where(char.IsDigit).ToArray());
}
