using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Admin paneli: özet kutuları ve satış raporu. Sadece Admin rolü girebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class PanelController : Controller
{
    private readonly VMotorsContext _db;

    public PanelController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Panel
    public async Task<IActionResult> Index()
    {
        var araclar = await _db.Araclar.AsNoTracking().ToListAsync();
        var satislar = await _db.Satislar.AsNoTracking()
            .Include(s => s.Arac)
            .Include(s => s.Musteri)
            .OrderByDescending(s => s.SatisTarihi)
            .ThenByDescending(s => s.Id)
            .ToListAsync();

        var model = new PanelViewModel
        {
            ToplamArac = araclar.Count,
            StoktakiArac = araclar.Count(a => a.Durum == AracDurumu.Stokta),
            RezerveArac = araclar.Count(a => a.Durum == AracDurumu.Rezerve),
            SatilanArac = araclar.Count(a => a.Durum == AracDurumu.Satildi),
            MusteriSayisi = await _db.Musteriler.CountAsync(),
            KullaniciSayisi = await _db.Kullanicilar.CountAsync(),
            BekleyenTalepSayisi = await _db.Talepler.CountAsync(t => t.Durum == TalepDurumu.Beklemede),

            ToplamCiro = satislar.Sum(s => s.SatisTutari),
            ToplamKar = satislar.Sum(s => s.Kar),
            // Stok değeri: henüz satılmamış araçların satış fiyatları toplamı
            StokDegeri = araclar.Where(a => a.Durum != AracDurumu.Satildi).Sum(a => a.SatisFiyati),

            SonSatislar = satislar.Take(5).ToList(),
            BekleyenTalepler = await _db.Talepler.AsNoTracking()
                .Include(t => t.Arac)
                .Include(t => t.Kullanici)
                .Where(t => t.Durum == TalepDurumu.Beklemede)
                .OrderByDescending(t => t.OlusturmaTarihi)
                .Take(5)
                .ToListAsync(),

            // Stoktaki araçların markalara göre dağılımı
            MarkaDagilimi = araclar
                .Where(a => a.Durum != AracDurumu.Satildi)
                .GroupBy(a => a.Marka)
                .Select(g => new GrupOzeti { Ad = g.Key, Adet = g.Count(), Ciro = g.Sum(a => a.SatisFiyati) })
                .OrderByDescending(g => g.Adet)
                .ThenBy(g => g.Ad)
                .Take(6) // panelde en çok stoğu olan 6 marka gösterilir
                .ToList()
        };

        return View(model);
    }

    // GET: /Panel/Rapor?baslangic=2026-01-01&bitis=2026-12-31
    public async Task<IActionResult> Rapor(DateTime? baslangic, DateTime? bitis)
    {
        // Tarih verilmezse son 6 ay gösterilir.
        var bas = (baslangic ?? DateTime.Today.AddMonths(-6)).Date;
        var bit = (bitis ?? DateTime.Today).Date;
        if (bit < bas)
        {
            (bas, bit) = (bit, bas); // ters girildiyse yer değiştir
        }
        var bitisSonu = bit.AddDays(1);

        var satislar = await _db.Satislar.AsNoTracking()
            .Include(s => s.Arac)
            .Include(s => s.Musteri)
            .Where(s => s.SatisTarihi >= bas && s.SatisTarihi < bitisSonu)
            .OrderByDescending(s => s.SatisTarihi)
            .ToListAsync();

        var model = new RaporViewModel
        {
            Baslangic = bas,
            Bitis = bit,
            Satislar = satislar,
            SatisAdedi = satislar.Count,
            ToplamCiro = satislar.Sum(s => s.SatisTutari),
            ToplamKar = satislar.Sum(s => s.Kar),
            OrtalamaKar = satislar.Count == 0 ? 0 : satislar.Sum(s => s.Kar) / satislar.Count,

            AylikOzet = satislar
                .GroupBy(s => new DateTime(s.SatisTarihi.Year, s.SatisTarihi.Month, 1))
                .OrderBy(g => g.Key)
                .Select(g => new GrupOzeti
                {
                    Ad = Bicim.AyAdi(g.Key),
                    Adet = g.Count(),
                    Ciro = g.Sum(s => s.SatisTutari),
                    Kar = g.Sum(s => s.Kar)
                })
                .ToList(),

            MarkaOzeti = satislar
                .GroupBy(s => s.Arac?.Marka ?? "-")
                .Select(g => new GrupOzeti
                {
                    Ad = g.Key,
                    Adet = g.Count(),
                    Ciro = g.Sum(s => s.SatisTutari),
                    Kar = g.Sum(s => s.Kar)
                })
                .OrderByDescending(g => g.Kar)
                .ToList(),

            OdemeOzeti = satislar
                .GroupBy(s => s.OdemeTipi)
                .Select(g => new GrupOzeti
                {
                    Ad = g.Key,
                    Adet = g.Count(),
                    Ciro = g.Sum(s => s.SatisTutari),
                    Kar = g.Sum(s => s.Kar)
                })
                .OrderByDescending(g => g.Ciro)
                .ToList()
        };

        return View(model);
    }
}
