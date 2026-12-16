using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Satış yönetimi (CRUD + kâr hesabı). Sadece Admin rolü girebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class SatislarController : Controller
{
    private readonly VMotorsContext _db;

    public SatislarController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Satislar?arama=...&baslangic=...&bitis=...
    public async Task<IActionResult> Index(string? arama, DateTime? baslangic, DateTime? bitis)
    {
        var sorgu = _db.Satislar.AsNoTracking()
            .Include(s => s.Arac)      // kâr hesabı için aracın alış fiyatı gerekli
            .Include(s => s.Musteri)
            .AsQueryable();

        if (baslangic.HasValue)
        {
            var bas = baslangic.Value.Date;
            sorgu = sorgu.Where(s => s.SatisTarihi >= bas);
        }
        if (bitis.HasValue)
        {
            var bitisSonu = bitis.Value.Date.AddDays(1);
            sorgu = sorgu.Where(s => s.SatisTarihi < bitisSonu);
        }

        var satislar = await sorgu
            .OrderByDescending(s => s.SatisTarihi)
            .ThenByDescending(s => s.Id)
            .ToListAsync();

        // Arama: araç marka/modeli ya da müşteri adında (Türkçe harf kurallarıyla)
        if (!string.IsNullOrWhiteSpace(arama))
        {
            satislar = satislar.Where(s => Arama.Uyuyor(arama, s.Arac?.Marka, s.Arac?.ModelAdi, s.Musteri?.AdSoyad)).ToList();
        }

        return View(new SatisListeViewModel
        {
            Satislar = satislar,
            Arama = arama,
            Baslangic = baslangic,
            Bitis = bitis,
            ToplamCiro = satislar.Sum(s => s.SatisTutari),
            ToplamKar = satislar.Sum(s => s.Kar)
        });
    }

    // GET: /Satislar/Detay/5
    public async Task<IActionResult> Detay(int id)
    {
        var satis = await _db.Satislar.AsNoTracking()
            .Include(s => s.Arac)
            .Include(s => s.Musteri)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (satis == null)
        {
            return NotFound();
        }
        return View(satis);
    }

    // GET: /Satislar/Ekle?aracId=3
    [HttpGet]
    public async Task<IActionResult> Ekle(int? aracId, int? musteriId)
    {
        var satis = new Satis { SatisTarihi = DateTime.Today };

        if (aracId.HasValue)
        {
            var arac = await _db.Araclar.FindAsync(aracId.Value);
            if (arac != null && arac.Durum != AracDurumu.Satildi)
            {
                satis.AracId = arac.Id;
                satis.SatisTutari = arac.SatisFiyati; // öneri olarak liste fiyatı gelsin
            }
        }
        if (musteriId.HasValue)
        {
            satis.MusteriId = musteriId.Value;
        }

        await ListeleriDoldur(null);
        return View(satis);
    }

    // POST: /Satislar/Ekle
    [HttpPost]
    public async Task<IActionResult> Ekle(Satis form)
    {
        var arac = await _db.Araclar.FindAsync(form.AracId);
        if (arac != null && arac.Durum == AracDurumu.Satildi)
        {
            ModelState.AddModelError(nameof(Satis.AracId), "Bu araç zaten satılmış.");
        }
        await OrtakKontroller(form, arac);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(null);
            return View(form);
        }

        var satis = new Satis
        {
            AracId = form.AracId,
            MusteriId = form.MusteriId,
            SatisTarihi = form.SatisTarihi.Date,
            SatisTutari = form.SatisTutari,
            OdemeTipi = form.OdemeTipi,
            Notlar = string.IsNullOrWhiteSpace(form.Notlar) ? null : form.Notlar.Trim()
        };

        arac!.Durum = AracDurumu.Satildi; // satış yapılınca araç stoktan düşer
        _db.Satislar.Add(satis);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{arac.Baslik} satışı kaydedildi. Araç durumu \"Satıldı\" yapıldı.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Satislar/Duzenle/5
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var satis = await _db.Satislar.FindAsync(id);
        if (satis == null)
        {
            return NotFound();
        }

        await ListeleriDoldur(satis.AracId);
        return View(satis);
    }

    // POST: /Satislar/Duzenle/5
    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, Satis form)
    {
        var satis = await _db.Satislar.Include(s => s.Arac).FirstOrDefaultAsync(s => s.Id == id);
        if (satis == null)
        {
            return NotFound();
        }

        var yeniArac = await _db.Araclar.FindAsync(form.AracId);
        var aracDegisti = form.AracId != satis.AracId;
        if (aracDegisti && yeniArac != null && yeniArac.Durum == AracDurumu.Satildi)
        {
            ModelState.AddModelError(nameof(Satis.AracId), "Seçilen araç zaten satılmış.");
        }
        await OrtakKontroller(form, yeniArac);

        if (!ModelState.IsValid)
        {
            form.Id = id;
            await ListeleriDoldur(satis.AracId);
            return View(form);
        }

        if (aracDegisti)
        {
            // Eski araç tekrar stoğa döner, yeni araç satıldı olur.
            if (satis.Arac != null)
            {
                satis.Arac.Durum = AracDurumu.Stokta;
            }
            yeniArac!.Durum = AracDurumu.Satildi;
        }

        satis.AracId = form.AracId;
        satis.MusteriId = form.MusteriId;
        satis.SatisTarihi = form.SatisTarihi.Date;
        satis.SatisTutari = form.SatisTutari;
        satis.OdemeTipi = form.OdemeTipi;
        satis.Notlar = string.IsNullOrWhiteSpace(form.Notlar) ? null : form.Notlar.Trim();

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Satış kaydı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Satislar/Sil/5  → satış silinince araç tekrar "Stokta" olur
    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var satis = await _db.Satislar.Include(s => s.Arac).FirstOrDefaultAsync(s => s.Id == id);
        if (satis == null)
        {
            return NotFound();
        }

        if (satis.Arac != null)
        {
            satis.Arac.Durum = AracDurumu.Stokta;
        }
        _db.Satislar.Remove(satis);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Satış kaydı silindi. Araç tekrar stoğa alındı.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Yardımcı metotlar ----------

    /// <summary>Ekleme ve güncellemede ortak olan kontroller.</summary>
    private async Task OrtakKontroller(Satis form, Arac? arac)
    {
        if (form.AracId > 0 && arac == null)
        {
            ModelState.AddModelError(nameof(Satis.AracId), "Seçilen araç bulunamadı.");
        }
        if (form.MusteriId > 0 && !await _db.Musteriler.AnyAsync(m => m.Id == form.MusteriId))
        {
            ModelState.AddModelError(nameof(Satis.MusteriId), "Seçilen müşteri bulunamadı.");
        }
        if (form.SatisTarihi.Date > DateTime.Today)
        {
            ModelState.AddModelError(nameof(Satis.SatisTarihi), "Satış tarihi bugünden ileri olamaz.");
        }
        if (!string.IsNullOrEmpty(form.OdemeTipi) && !Sabitler.OdemeTipleri.Contains(form.OdemeTipi))
        {
            ModelState.AddModelError(nameof(Satis.OdemeTipi), "Listeden bir ödeme tipi seçiniz.");
        }
    }

    /// <summary>
    /// Formdaki açılır listeler için satılabilir araçları ve müşterileri hazırlar.
    /// Güncellemede satışın kendi aracı (satıldı olsa da) listede yer alır.
    /// </summary>
    private async Task ListeleriDoldur(int? mevcutAracId)
    {
        ViewBag.Araclar = await _db.Araclar.AsNoTracking()
            .Where(a => a.Durum != AracDurumu.Satildi || a.Id == mevcutAracId)
            .OrderBy(a => a.Marka).ThenBy(a => a.ModelAdi)
            .ToListAsync();

        ViewBag.Musteriler = await _db.Musteriler.AsNoTracking()
            .OrderBy(m => m.AdSoyad)
            .ToListAsync();
    }
}
