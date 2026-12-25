using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Giriş, kayıt, çıkış ve profil işlemleri.</summary>
public class HesapController : Controller
{
    private readonly VMotorsContext _db;

    public HesapController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Hesap/Giris  → giriş formunu gösterir
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Giris(string? returnUrl = null)
    {
        // Misafir kullanıcı da kendi hesabıyla giriş yapabilsin diye formu görebilir.
        if (User.Identity?.IsAuthenticated == true && !MisafirYardimcisi.MisafirMi(User))
        {
            return RedirectToAction("Panelim", "Home");
        }
        return View(new GirisViewModel { DonusAdresi = returnUrl });
    }

    // POST: /Hesap/Giris  → formdan gelen bilgileri kontrol eder
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Giris(GirisViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var kullanici = await _db.Kullanicilar.FirstOrDefaultAsync(k => k.Email == email);

        if (kullanici == null || !SifreYardimcisi.Dogrula(kullanici.SifreHash, model.Sifre))
        {
            // Hangi bilginin yanlış olduğunu söylemiyoruz (güvenlik).
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(model);
        }

        await OturumAc(kullanici, model.BeniHatirla);

        // Kullanıcı korumalı bir sayfaya gitmeye çalışırken girişe yönlendiyse oraya geri gönder.
        if (!string.IsNullOrEmpty(model.DonusAdresi) && Url.IsLocalUrl(model.DonusAdresi))
        {
            return Redirect(model.DonusAdresi);
        }
        return RedirectToAction("Panelim", "Home"); // Panelim role göre yönlendirir
    }

    // GET: /Hesap/Kayit
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Kayit(string? returnUrl = null)
    {
        // Misafir kullanıcı kayıt olunca hesabı kalıcı hesaba çevrilir (talepleri korunur).
        if (User.Identity?.IsAuthenticated == true && !MisafirYardimcisi.MisafirMi(User))
        {
            return RedirectToAction("Panelim", "Home");
        }
        ViewBag.Misafir = MisafirYardimcisi.MisafirMi(User);
        // Siteden "Talep Et" butonuyla gelindiyse kayıttan sonra o sayfaya dönülür.
        return View(new KayitViewModel { DonusAdresi = returnUrl });
    }

    // POST: /Hesap/Kayit  → yeni hesap her zaman "Kullanici" rolüyle açılır
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Kayit(KayitViewModel model)
    {
        var email = (model.Email ?? "").Trim().ToLowerInvariant();

        if (ModelState.IsValid && await _db.Kullanicilar.AnyAsync(k => k.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi ile kayıtlı bir hesap zaten var.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Misafir = MisafirYardimcisi.MisafirMi(User);
            return View(model);
        }

        // Misafir olarak kullanan kişi kayıt olursa yeni hesap açılmaz; misafir hesabı
        // kalıcı hesaba çevrilir. Böylece misafirken oluşturduğu talepler kaybolmaz.
        if (User.Identity?.IsAuthenticated == true && MisafirYardimcisi.MisafirMi(User)
            && int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var misafirId))
        {
            var misafir = await _db.Kullanicilar.FirstOrDefaultAsync(k => k.Id == misafirId);
            if (misafir != null)
            {
                misafir.AdSoyad = model.AdSoyad.Trim();
                misafir.Email = email;
                misafir.Telefon = model.Telefon?.Trim();
                misafir.SifreHash = SifreYardimcisi.Hashle(model.Sifre);
                BildirimYardimcisi.Ekle(_db, "Yeni üye",
                    $"{misafir.AdSoyad} ({misafir.Email}) misafir hesabını kalıcı hesaba çevirdi.",
                    Url.Action("Index", "Kullanicilar"));
                await _db.SaveChangesAsync();

                await OturumAc(misafir, false);
                TempData["Basari"] = "Hesabınız kaydedildi. Misafirken oluşturduğunuz talepler hesabınızda duruyor.";
                if (!string.IsNullOrEmpty(model.DonusAdresi) && Url.IsLocalUrl(model.DonusAdresi))
                {
                    return Redirect(model.DonusAdresi);
                }
                return RedirectToAction("Panelim", "Home");
            }
        }

        var kullanici = new Kullanici
        {
            AdSoyad = model.AdSoyad.Trim(),
            Email = email,
            Telefon = model.Telefon?.Trim(),
            SifreHash = SifreYardimcisi.Hashle(model.Sifre),
            Rol = Roller.Kullanici
        };

        _db.Kullanicilar.Add(kullanici);
        BildirimYardimcisi.Ekle(_db, "Yeni üye",
            $"{kullanici.AdSoyad} ({kullanici.Email}) siteden kayıt oldu.",
            Url.Action("Index", "Kullanicilar"));
        await _db.SaveChangesAsync();

        await OturumAc(kullanici, false);
        TempData["Basari"] = "Hesabınız oluşturuldu. VMotors'a hoş geldiniz!";

        // Kullanıcı bir aracın "Talep Et" butonundan geldiyse doğrudan talep formuna döner.
        if (!string.IsNullOrEmpty(model.DonusAdresi) && Url.IsLocalUrl(model.DonusAdresi))
        {
            return Redirect(model.DonusAdresi);
        }
        return RedirectToAction("Panelim", "Home");
    }

    // POST: /Hesap/Cikis
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Cikis()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Giris));
    }

    // GET: /Hesap/ErisimEngellendi  → yetkisiz sayfaya girmeye çalışınca
    [AllowAnonymous]
    public IActionResult ErisimEngellendi()
    {
        return View();
    }

    // GET: /Hesap/Profil  → kullanıcının kendi bilgileri
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Profil()
    {
        var kullanici = await _db.Kullanicilar.FindAsync(User.KullaniciId());
        if (kullanici == null)
        {
            return RedirectToAction(nameof(Giris));
        }

        return View(new ProfilViewModel
        {
            AdSoyad = kullanici.AdSoyad,
            Email = kullanici.Email,
            Rol = kullanici.Rol,
            KayitTarihi = kullanici.KayitTarihi,
            Telefon = kullanici.Telefon
        });
    }

    // POST: /Hesap/Profil
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Profil(ProfilViewModel model)
    {
        var kullanici = await _db.Kullanicilar.FindAsync(User.KullaniciId());
        if (kullanici == null)
        {
            return RedirectToAction(nameof(Giris));
        }

        // Şifre değiştirilmek isteniyorsa mevcut şifre doğru girilmeli.
        if (!string.IsNullOrEmpty(model.YeniSifre))
        {
            if (string.IsNullOrEmpty(model.MevcutSifre) || !SifreYardimcisi.Dogrula(kullanici.SifreHash, model.MevcutSifre))
            {
                ModelState.AddModelError(nameof(model.MevcutSifre), "Mevcut şifreniz hatalı.");
            }
        }

        if (!ModelState.IsValid)
        {
            // Ekranda sadece gösterilen alanları tekrar doldur.
            model.Email = kullanici.Email;
            model.Rol = kullanici.Rol;
            model.KayitTarihi = kullanici.KayitTarihi;
            return View(model);
        }

        kullanici.AdSoyad = model.AdSoyad.Trim();
        kullanici.Telefon = model.Telefon?.Trim();
        if (!string.IsNullOrEmpty(model.YeniSifre))
        {
            kullanici.SifreHash = SifreYardimcisi.Hashle(model.YeniSifre);
        }
        await _db.SaveChangesAsync();

        await OturumAc(kullanici, false); // menüdeki ad güncellensin
        TempData["Basari"] = string.IsNullOrEmpty(model.YeniSifre)
            ? "Profil bilgileriniz güncellendi."
            : "Profil bilgileriniz ve şifreniz güncellendi.";
        return RedirectToAction(nameof(Profil));
    }

    /// <summary>
    /// Kullanıcının kimlik bilgilerini (Id, ad, e-posta, rol) şifreli bir çereze yazar.
    /// Sonraki isteklerde tarayıcı bu çerezi gönderir ve sistem kullanıcıyı tanır.
    /// </summary>
    private async Task OturumAc(Kullanici kullanici, bool beniHatirla)
    {
        var bilgiler = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, kullanici.Id.ToString()),
            new(ClaimTypes.Name, kullanici.AdSoyad),
            new(ClaimTypes.Email, kullanici.Email),
            new(ClaimTypes.Role, kullanici.Rol)
        };

        var kimlik = new ClaimsIdentity(bilgiler, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(kimlik),
            new AuthenticationProperties { IsPersistent = beniHatirla });
    }
}
