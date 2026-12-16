using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>
/// Admin bildirimleri: kullanıcılar talep oluşturunca, güncelleyince, iptal edince ya da
/// kayıt olunca oluşan kayıtlar. Sadece Admin girebilir.
/// </summary>
[Authorize(Roles = Roller.Admin)]
public class BildirimlerController : Controller
{
    private readonly VMotorsContext _db;

    public BildirimlerController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Bildirimler  → bütün bildirimler, en yenisi üstte
    public async Task<IActionResult> Index()
    {
        var bildirimler = await _db.Bildirimler.AsNoTracking()
            .OrderByDescending(b => b.Id)
            .Take(100)
            .ToListAsync();
        return View(bildirimler);
    }

    // GET: /Bildirimler/Yeni?sonId=12  → site.js 10 saniyede bir çağırır, JSON döner.
    // sonId: tarayıcının en son gösterdiği bildirimin numarası. Ondan yeni ve okunmamış olanlar gelir.
    [HttpGet]
    public async Task<IActionResult> Yeni(int sonId)
    {
        var okunmamis = await _db.Bildirimler.CountAsync(b => !b.Okundu);

        var yeniler = await _db.Bildirimler.AsNoTracking()
            .Where(b => b.Id > sonId && !b.Okundu)
            .OrderByDescending(b => b.Id)
            .Take(3)                     // aynı anda en fazla 3 kutucuk çıksın
            .ToListAsync();

        return Json(new
        {
            okunmamis,
            yeni = yeniler.OrderBy(b => b.Id).Select(b => new
            {
                id = b.Id,
                tur = b.Tur,
                mesaj = b.Mesaj,
                zaman = b.Tarih.Date == DateTime.Today ? b.Tarih.ToString("HH:mm") : b.Tarih.ToString("dd.MM.yyyy HH:mm"),
                adres = Url.Action(nameof(Ac), new { id = b.Id })
            })
        });
    }

    // GET: /Bildirimler/Ac/5  → bildirimi okundu yapar ve ilgili sayfaya götürür
    // (kutucuktaki "Görüntüle" bağlantısı buraya gelir)
    [HttpGet]
    public async Task<IActionResult> Ac(int id)
    {
        var bildirim = await _db.Bildirimler.FindAsync(id);
        if (bildirim == null)
        {
            return NotFound();
        }

        bildirim.Okundu = true;
        await _db.SaveChangesAsync();

        // Sadece kendi sitemizin adresine yönlendir
        if (!string.IsNullOrEmpty(bildirim.Baglanti) && Url.IsLocalUrl(bildirim.Baglanti))
        {
            return Redirect(bildirim.Baglanti);
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Bildirimler/TumunuOku  → bütün bildirimleri okundu yapar
    [HttpPost]
    public async Task<IActionResult> TumunuOku()
    {
        var okunmamislar = await _db.Bildirimler.Where(b => !b.Okundu).ToListAsync();
        foreach (var bildirim in okunmamislar)
        {
            bildirim.Okundu = true;
        }
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{okunmamislar.Count} bildirim okundu olarak işaretlendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Bildirimler/Sil/5
    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var bildirim = await _db.Bildirimler.FindAsync(id);
        if (bildirim != null)
        {
            _db.Bildirimler.Remove(bildirim);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Bildirim silindi.";
        }
        return RedirectToAction(nameof(Index));
    }
}
