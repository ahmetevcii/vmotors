using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>
/// Herkese açık site ana sayfası (giriş gerekmez) ve giriş yapan kişiyi rolüne göre doğru panele götüren "Panelim".
/// </summary>
public class HomeController : Controller
{
    private readonly VMotorsContext _db;

    public HomeController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /  → HERKESE AÇIK SİTE: öne çıkan araçlar, markalar, nasıl çalışır. Giriş gerekmez.
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        // Satılmış araçlar sitede gösterilmez.
        var araclar = await _db.Araclar.AsNoTracking()
            .Where(a => a.Durum != AracDurumu.Satildi)
            .ToListAsync();

        var model = new SiteAnaSayfaViewModel
        {
            AracSayisi = araclar.Count,
            OneCikanAraclar = araclar.OrderByDescending(a => a.SatisFiyati).Take(6).ToList(),
            Markalar = araclar
                .GroupBy(a => a.Marka)
                .Select(g => new GrupOzeti { Ad = g.Key, Adet = g.Count() })
                .OrderByDescending(g => g.Adet).ThenBy(g => g.Ad)
                .ToList()
        };

        return View(model);
    }

    // GET: /Home/Panelim  → Admin ise yönetim paneline, Kullanıcı ise kullanıcı paneline
    [Authorize]
    public async Task<IActionResult> Panelim()
    {
        if (User.IsInRole(Roller.Admin))
        {
            return RedirectToAction("Index", "Panel");
        }

        var kullaniciId = User.KullaniciId();

        var talepler = await _db.Talepler
            .Include(t => t.Arac)
            .Where(t => t.KullaniciId == kullaniciId)
            .OrderByDescending(t => t.OlusturmaTarihi)
            .ToListAsync();

        var model = new KullaniciPanelViewModel
        {
            AdSoyad = User.Identity?.Name ?? "",
            StoktakiArac = await _db.Araclar.CountAsync(a => a.Durum == AracDurumu.Stokta),
            ToplamTalep = talepler.Count,
            BekleyenTalep = talepler.Count(t => t.Durum == TalepDurumu.Beklemede),
            OnaylananTalep = talepler.Count(t => t.Durum == TalepDurumu.Onaylandi),
            SonTalepler = talepler.Take(5).ToList(),
            YeniAraclar = await _db.Araclar
                .Where(a => a.Durum == AracDurumu.Stokta)
                .OrderByDescending(a => a.EklenmeTarihi)
                .ThenByDescending(a => a.Id)
                .Take(4)
                .ToListAsync()
        };

        return View(model);
    }

    // Beklenmeyen hata sayfası
    [AllowAnonymous]
    public IActionResult Hata()
    {
        return View();
    }

    // 404 gibi durum kodları için sayfa
    [AllowAnonymous]
    public IActionResult Durum(int id)
    {
        ViewBag.Kod = id;
        return View();
    }
}
