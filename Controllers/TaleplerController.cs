using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Kullanıcılardan gelen taleplerin yönetimi. Sadece Admin rolü girebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class TaleplerController : Controller
{
    private readonly VMotorsContext _db;

    public TaleplerController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Talepler?durum=Beklemede
    public async Task<IActionResult> Index(TalepDurumu? durum)
    {
        var sorgu = _db.Talepler.AsNoTracking()
            .Include(t => t.Arac)
            .Include(t => t.Kullanici)
            .AsQueryable();

        if (durum.HasValue) sorgu = sorgu.Where(t => t.Durum == durum.Value);
        ViewBag.Durum = durum;

        // 12. hafta: durum düğmelerindeki sayılar (TalepOzetiViewModel, en alttaki metot)
        ViewBag.Ozet = await TalepOzetiAsync();

        return View(await sorgu.OrderByDescending(t => t.OlusturmaTarihi).ToListAsync());
    }

    // POST: /Talepler/Yanitla  → talebi onayla / reddet ve not yaz
    [HttpPost]
    public async Task<IActionResult> Yanitla(int id, TalepDurumu durum, string? adminNotu)
    {
        var talep = await _db.Talepler.Include(t => t.Arac).FirstOrDefaultAsync(t => t.Id == id);
        if (talep == null)
        {
            return NotFound();
        }

        if (adminNotu != null && adminNotu.Length > 500)
        {
            TempData["Hata"] = "Not en fazla 500 karakter olabilir.";
            return RedirectToAction(nameof(Index));
        }

        if (talep.Durum == TalepDurumu.Iptal)
        {
            TempData["Hata"] = "Kullanıcının iptal ettiği talep yanıtlanamaz.";
            return RedirectToAction(nameof(Index));
        }
        if (durum == TalepDurumu.Iptal)
        {
            TempData["Hata"] = "İptal işlemini sadece talebi oluşturan kullanıcı yapabilir.";
            return RedirectToAction(nameof(Index));
        }

        var oncekiDurum = talep.Durum;
        talep.Durum = durum;
        talep.AdminNotu = string.IsNullOrWhiteSpace(adminNotu) ? null : adminNotu.Trim();

        var satinAlmaTalebi = talep.TalepTipi == Sabitler.SatinAlma && talep.Arac != null;

        // Satın alma talebi onaylanırsa araç başkasına satılmasın diye rezerve edilir.
        if (satinAlmaTalebi && durum == TalepDurumu.Onaylandi && talep.Arac!.Durum == AracDurumu.Stokta)
        {
            talep.Arac.Durum = AracDurumu.Rezerve;
        }

        // Daha önce verilen onay geri alınırsa ve aracı rezerve tutan başka onaylı talep yoksa
        // araç tekrar stoğa döner.
        if (satinAlmaTalebi && oncekiDurum == TalepDurumu.Onaylandi && durum != TalepDurumu.Onaylandi &&
            talep.Arac!.Durum == AracDurumu.Rezerve)
        {
            var baskaOnayliTalepVar = await _db.Talepler.AnyAsync(t =>
                t.Id != talep.Id && t.AracId == talep.AracId &&
                t.TalepTipi == Sabitler.SatinAlma && t.Durum == TalepDurumu.Onaylandi);

            if (!baskaOnayliTalepVar)
            {
                talep.Arac.Durum = AracDurumu.Stokta;
            }
        }

        await _db.SaveChangesAsync();

        TempData["Basari"] = "Talep yanıtlandı.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Talepler/SatisaCevir/5
    // Onaylanmış satın alma talebini satış formuna taşır. Talebi açan kullanıcı müşteri
    // listesinde yoksa (e-posta adresine göre bakılır) adı ve telefonuyla müşteri kaydı açılır.
    [HttpPost]
    public async Task<IActionResult> SatisaCevir(int id)
    {
        var talep = await _db.Talepler
            .Include(t => t.Arac)
            .Include(t => t.Kullanici)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (talep == null || talep.Arac == null || talep.Kullanici == null)
        {
            return NotFound();
        }

        if (talep.Durum != TalepDurumu.Onaylandi || talep.TalepTipi != Sabitler.SatinAlma)
        {
            TempData["Hata"] = "Yalnızca onaylanmış satın alma talepleri satışa çevrilebilir.";
            return RedirectToAction(nameof(Index));
        }
        if (talep.Arac.Durum == AracDurumu.Satildi)
        {
            TempData["Hata"] = "Bu araç zaten satılmış.";
            return RedirectToAction(nameof(Index));
        }

        var kullanici = talep.Kullanici;
        var musteri = await _db.Musteriler.FirstOrDefaultAsync(m => m.Email == kullanici.Email);

        if (musteri == null)
        {
            if (string.IsNullOrWhiteSpace(kullanici.Telefon))
            {
                // Müşteri kaydında telefon zorunlu; kullanıcının telefonu yoksa kaydı admin elle açar.
                TempData["Hata"] = $"{kullanici.AdSoyad} için müşteri kaydı açılamadı: profilinde telefon numarası yok. Müşteriyi elle ekleyip satış formunda seçin.";
                return RedirectToAction("Ekle", "Satislar", new { aracId = talep.AracId });
            }

            musteri = new Musteri
            {
                AdSoyad = kullanici.AdSoyad,
                Telefon = kullanici.Telefon,
                Email = kullanici.Email,
                KayitTarihi = DateTime.Now
            };
            _db.Musteriler.Add(musteri);
            await _db.SaveChangesAsync();

            TempData["Basari"] = $"{musteri.AdSoyad} müşteri listesine eklendi. Satış bilgilerini tamamlayıp kaydedin.";
        }

        return RedirectToAction("Ekle", "Satislar", new { aracId = talep.AracId, musteriId = musteri.Id });
    }

    // POST: /Talepler/Sil/5
    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var talep = await _db.Talepler.FindAsync(id);
        if (talep == null)
        {
            return NotFound();
        }

        _db.Talepler.Remove(talep);
        await _db.SaveChangesAsync();

        TempData["Basari"] = "Talep silindi.";
        return RedirectToAction(nameof(Index));
    }

    // 12. hafta (OrderStatsViewModel gibi): her durumdan kaç talep olduğunu Count() ile sayar.
    private async Task<TalepOzetiViewModel> TalepOzetiAsync()
    {
        return new TalepOzetiViewModel
        {
            Toplam = await _db.Talepler.CountAsync(),
            Beklemede = await _db.Talepler.CountAsync(t => t.Durum == TalepDurumu.Beklemede),
            Onaylandi = await _db.Talepler.CountAsync(t => t.Durum == TalepDurumu.Onaylandi),
            Reddedildi = await _db.Talepler.CountAsync(t => t.Durum == TalepDurumu.Reddedildi),
            Iptal = await _db.Talepler.CountAsync(t => t.Durum == TalepDurumu.Iptal)
        };
    }
}
