using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>
/// Kullanıcının kendi talepleri: oluşturma, listeleme, güncelleme, iptal.
/// Sadece Kullanıcı rolü girebilir ve herkes yalnızca KENDİ taleplerini görür.
/// </summary>
[Authorize(Roles = Roller.Kullanici)]
public class TaleplerimController : Controller
{
    private readonly VMotorsContext _db;

    public TaleplerimController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Taleplerim
    public async Task<IActionResult> Index()
    {
        var kullaniciId = User.KullaniciId();

        var talepler = await _db.Talepler.AsNoTracking()
            .Include(t => t.Arac)
            .Where(t => t.KullaniciId == kullaniciId)   // sadece giriş yapan kişinin kayıtları
            .OrderByDescending(t => t.OlusturmaTarihi)
            .ToListAsync();

        return View(talepler);
    }

    // GET: /Taleplerim/Olustur?aracId=3
    [HttpGet]
    public async Task<IActionResult> Olustur(int aracId, string? tip)
    {
        var arac = await _db.Araclar.AsNoTracking().FirstOrDefaultAsync(a => a.Id == aracId);
        if (arac == null)
        {
            // Adres elle yazıldıysa ya da araç silindiyse: hata sayfası yerine galeriye yönlendir
            TempData["Hata"] = "Talep oluşturmak için önce galeriden bir araç seçin.";
            return RedirectToAction("Index", "Galeri");
        }
        if (arac.Durum == AracDurumu.Satildi)
        {
            TempData["Hata"] = "Bu araç satılmış, talep oluşturulamaz.";
            return RedirectToAction("Index", "Galeri");
        }

        return View(new TalepFormViewModel
        {
            AracId = arac.Id,
            Arac = arac,
            TalepTipi = Sabitler.TalepTipleri.Contains(tip) ? tip! : Sabitler.TestSurusu
        });
    }

    // POST: /Taleplerim/Olustur
    [HttpPost]
    public async Task<IActionResult> Olustur(TalepFormViewModel model)
    {
        var kullaniciId = User.KullaniciId();

        var arac = await _db.Araclar.AsNoTracking().FirstOrDefaultAsync(a => a.Id == model.AracId);
        if (arac == null)
        {
            return NotFound();
        }

        if (arac.Durum == AracDurumu.Satildi)
        {
            ModelState.AddModelError(string.Empty, "Bu araç satılmış, talep oluşturulamaz.");
        }
        OrtakKontroller(model);

        var ayniTalepVar = await _db.Talepler.AnyAsync(t =>
            t.AracId == model.AracId && t.KullaniciId == kullaniciId &&
            t.TalepTipi == model.TalepTipi && t.Durum == TalepDurumu.Beklemede);
        if (ayniTalepVar)
        {
            ModelState.AddModelError(string.Empty, "Bu araç için aynı tipte bekleyen bir talebiniz zaten var.");
        }

        if (!ModelState.IsValid)
        {
            model.Arac = arac;
            return View(model);
        }

        _db.Talepler.Add(new Talep
        {
            AracId = arac.Id,
            KullaniciId = kullaniciId,   // formdan değil, oturumdan alınır (başkası adına talep açılamaz)
            TalepTipi = model.TalepTipi,
            IstenenTarih = model.IstenenTarih?.Date,
            Mesaj = string.IsNullOrWhiteSpace(model.Mesaj) ? null : model.Mesaj.Trim(),
            Durum = TalepDurumu.Beklemede,
            OlusturmaTarihi = DateTime.Now
        });

        // Admine bildirim: "Ahmet, Ferrari LaFerrari (2015) için satın alma talebi oluşturdu."
        BildirimYardimcisi.Ekle(_db, "Yeni talep",
            $"{User.Identity?.Name}, {arac.Baslik} için {BildirimYardimcisi.KucukHarf(model.TalepTipi)} talebi oluşturdu.",
            Url.Action("Index", "Talepler", new { durum = TalepDurumu.Beklemede }));

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Talebiniz alındı. Durumunu bu sayfadan takip edebilirsiniz.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Taleplerim/Duzenle/5  → sadece "Beklemede" olan kendi talebi
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var talep = await KendiTalebiniBul(id);
        if (talep == null)
        {
            return NotFound();
        }
        if (talep.Durum != TalepDurumu.Beklemede)
        {
            TempData["Hata"] = "Sadece beklemedeki talepler güncellenebilir.";
            return RedirectToAction(nameof(Index));
        }

        return View(new TalepFormViewModel
        {
            Id = talep.Id,
            AracId = talep.AracId,
            Arac = talep.Arac,
            TalepTipi = talep.TalepTipi,
            IstenenTarih = talep.IstenenTarih,
            Mesaj = talep.Mesaj
        });
    }

    // POST: /Taleplerim/Duzenle/5
    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, TalepFormViewModel model)
    {
        var talep = await KendiTalebiniBul(id);
        if (talep == null)
        {
            return NotFound();
        }
        if (talep.Durum != TalepDurumu.Beklemede)
        {
            TempData["Hata"] = "Sadece beklemedeki talepler güncellenebilir.";
            return RedirectToAction(nameof(Index));
        }

        OrtakKontroller(model);

        if (!ModelState.IsValid)
        {
            model.Id = id;
            model.AracId = talep.AracId;
            model.Arac = talep.Arac;
            return View(model);
        }

        talep.TalepTipi = model.TalepTipi;
        talep.IstenenTarih = model.IstenenTarih?.Date;
        talep.Mesaj = string.IsNullOrWhiteSpace(model.Mesaj) ? null : model.Mesaj.Trim();

        BildirimYardimcisi.Ekle(_db, "Talep güncellendi",
            $"{User.Identity?.Name}, {talep.Arac?.Baslik} için {BildirimYardimcisi.KucukHarf(talep.TalepTipi)} talebini güncelledi.",
            Url.Action("Index", "Talepler", new { durum = TalepDurumu.Beklemede }));

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Talebiniz güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Taleplerim/Iptal/5  → beklemedeki talebi iptal eder
    [HttpPost]
    public async Task<IActionResult> Iptal(int id)
    {
        var talep = await KendiTalebiniBul(id);
        if (talep == null)
        {
            return NotFound();
        }

        if (talep.Durum == TalepDurumu.Beklemede)
        {
            talep.Durum = TalepDurumu.Iptal;

            BildirimYardimcisi.Ekle(_db, "Talep iptal edildi",
                $"{User.Identity?.Name}, {talep.Arac?.Baslik} için {BildirimYardimcisi.KucukHarf(talep.TalepTipi)} talebini iptal etti.",
                Url.Action("Index", "Talepler", new { durum = TalepDurumu.Iptal }));

            await _db.SaveChangesAsync();
            TempData["Basari"] = "Talebiniz iptal edildi.";
        }
        else
        {
            TempData["Hata"] = "Sadece beklemedeki talepler iptal edilebilir.";
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Taleplerim/Sil/5  → sonuçlanmış ya da iptal edilmiş talebi listeden kaldırır
    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var talep = await KendiTalebiniBul(id);
        if (talep == null)
        {
            return NotFound();
        }

        _db.Talepler.Remove(talep);

        BildirimYardimcisi.Ekle(_db, "Talep silindi",
            $"{User.Identity?.Name}, {talep.Arac?.Baslik} için {BildirimYardimcisi.KucukHarf(talep.TalepTipi)} talebini listesinden sildi.",
            Url.Action("Index", "Talepler"));

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Talep silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Yardımcı metotlar ----------

    /// <summary>
    /// Talebi hem Id hem de giriş yapan kullanıcıya göre arar.
    /// Böylece adres çubuğuna başka bir Id yazan kişi başkasının talebine ulaşamaz.
    /// </summary>
    private async Task<Talep?> KendiTalebiniBul(int id)
    {
        var kullaniciId = User.KullaniciId();
        return await _db.Talepler
            .Include(t => t.Arac)
            .FirstOrDefaultAsync(t => t.Id == id && t.KullaniciId == kullaniciId);
    }

    private void OrtakKontroller(TalepFormViewModel model)
    {
        if (!string.IsNullOrEmpty(model.TalepTipi) && !Sabitler.TalepTipleri.Contains(model.TalepTipi))
        {
            ModelState.AddModelError(nameof(model.TalepTipi), "Listeden bir talep tipi seçiniz.");
        }
        if (model.TalepTipi == Sabitler.TestSurusu && !model.IstenenTarih.HasValue)
        {
            ModelState.AddModelError(nameof(model.IstenenTarih), "Test sürüşü için tarih seçmelisiniz.");
        }
        if (model.IstenenTarih.HasValue && model.IstenenTarih.Value.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.IstenenTarih), "Geçmiş bir tarih seçilemez.");
        }
    }
}
