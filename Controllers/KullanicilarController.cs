using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Kullanıcı ve rol yönetimi. Sadece Admin rolü girebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class KullanicilarController : Controller
{
    private readonly VMotorsContext _db;

    public KullanicilarController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Kullanicilar
    public async Task<IActionResult> Index()
    {
        var kullanicilar = await _db.Kullanicilar.AsNoTracking()
            .Include(k => k.Talepler)
            .OrderBy(k => k.Rol)
            .ThenBy(k => k.AdSoyad)
            .ToListAsync();

        return View(kullanicilar);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new KullaniciFormViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(KullaniciFormViewModel model)
    {
        var email = (model.Email ?? "").Trim().ToLowerInvariant();

        if (string.IsNullOrEmpty(model.Sifre))
        {
            ModelState.AddModelError(nameof(model.Sifre), "Yeni kullanıcı için şifre zorunludur.");
        }
        if (model.Rol != Roller.Admin && model.Rol != Roller.Kullanici)
        {
            ModelState.AddModelError(nameof(model.Rol), "Geçerli bir rol seçiniz.");
        }
        if (ModelState.IsValid && await _db.Kullanicilar.AnyAsync(k => k.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi başka bir kullanıcıda kayıtlı.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _db.Kullanicilar.Add(new Kullanici
        {
            AdSoyad = model.AdSoyad.Trim(),
            Email = email,
            Telefon = model.Telefon?.Trim(),
            Rol = model.Rol,
            SifreHash = SifreYardimcisi.Hashle(model.Sifre!)
        });
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{model.AdSoyad} kullanıcısı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici == null)
        {
            return NotFound();
        }

        return View(new KullaniciFormViewModel
        {
            Id = kullanici.Id,
            AdSoyad = kullanici.AdSoyad,
            Email = kullanici.Email,
            Telefon = kullanici.Telefon,
            Rol = kullanici.Rol
        });
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, KullaniciFormViewModel model)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici == null)
        {
            return NotFound();
        }

        var email = (model.Email ?? "").Trim().ToLowerInvariant();

        if (model.Rol != Roller.Admin && model.Rol != Roller.Kullanici)
        {
            ModelState.AddModelError(nameof(model.Rol), "Geçerli bir rol seçiniz.");
        }
        if (ModelState.IsValid && await _db.Kullanicilar.AnyAsync(k => k.Email == email && k.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi başka bir kullanıcıda kayıtlı.");
        }

        // Sistemde en az bir admin kalmalı; admin kendi rolünü de düşüremez.
        if (kullanici.Rol == Roller.Admin && model.Rol != Roller.Admin)
        {
            if (kullanici.Id == User.KullaniciId())
            {
                ModelState.AddModelError(nameof(model.Rol), "Kendi admin yetkinizi kaldıramazsınız.");
            }
            else if (await _db.Kullanicilar.CountAsync(k => k.Rol == Roller.Admin) <= 1)
            {
                ModelState.AddModelError(nameof(model.Rol), "Sistemde en az bir admin bulunmalıdır.");
            }
        }

        if (!ModelState.IsValid)
        {
            model.Id = id;
            return View(model);
        }

        kullanici.AdSoyad = model.AdSoyad.Trim();
        kullanici.Email = email;
        kullanici.Telefon = model.Telefon?.Trim();
        kullanici.Rol = model.Rol;
        if (!string.IsNullOrEmpty(model.Sifre))
        {
            kullanici.SifreHash = SifreYardimcisi.Hashle(model.Sifre); // boş bırakılırsa şifre aynı kalır
        }
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{kullanici.AdSoyad} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(id);
        if (kullanici == null)
        {
            return NotFound();
        }

        if (kullanici.Id == User.KullaniciId())
        {
            TempData["Hata"] = "Kendi hesabınızı silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }
        if (kullanici.Rol == Roller.Admin && await _db.Kullanicilar.CountAsync(k => k.Rol == Roller.Admin) <= 1)
        {
            TempData["Hata"] = "Sistemde en az bir admin bulunmalıdır.";
            return RedirectToAction(nameof(Index));
        }

        _db.Kullanicilar.Remove(kullanici); // kullanıcının talepleri de birlikte silinir (Cascade)
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{kullanici.AdSoyad} silindi.";
        return RedirectToAction(nameof(Index));
    }
}
