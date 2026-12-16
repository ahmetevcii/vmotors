using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Controllers;

/// <summary>Araç yönetimi (CRUD). Sadece Admin rolü girebilir.</summary>
[Authorize(Roles = Roller.Admin)]
public class AraclarController : Controller
{
    private readonly VMotorsContext _db;

    public AraclarController(VMotorsContext db)
    {
        _db = db;
    }

    // GET: /Araclar  → LİSTELEME (arama ve filtre ile)
    public async Task<IActionResult> Index(string? arama, AracDurumu? durum, string? yakit, decimal? minFiyat, decimal? maxFiyat, string? sirala)
    {
        var sorgu = _db.Araclar.AsNoTracking().AsQueryable();

        if (durum.HasValue)
        {
            sorgu = sorgu.Where(a => a.Durum == durum.Value);
        }
        if (!string.IsNullOrEmpty(yakit))
        {
            sorgu = sorgu.Where(a => a.YakitTipi == yakit);
        }

        var araclar = await sorgu.ToListAsync();

        // Arama: marka, model ya da plakada (Türkçe harf kurallarıyla; "ferrari 296" gibi birden çok kelime olabilir)
        if (!string.IsNullOrWhiteSpace(arama))
        {
            araclar = araclar.Where(a => Arama.Uyuyor(arama, a.Marka, a.ModelAdi, a.Plaka, a.Plaka?.Replace(" ", ""))).ToList();
        }
        araclar = FiyatFiltreleVeSirala(araclar, minFiyat, maxFiyat, sirala);

        return View(new AracListeViewModel
        {
            Araclar = araclar,
            Arama = arama,
            Durum = durum,
            Yakit = yakit,
            MinFiyat = minFiyat,
            MaxFiyat = maxFiyat,
            Sirala = sirala,
            ToplamKayit = await _db.Araclar.CountAsync()
        });
    }

    /// <summary>
    /// Fiyat aralığı ve sıralama. Kayıt sayısı az olduğu için bu adım bellekte yapılır.
    /// Galeri sayfası da aynı metodu kullanır.
    /// </summary>
    public static List<Arac> FiyatFiltreleVeSirala(List<Arac> araclar, decimal? minFiyat, decimal? maxFiyat, string? sirala)
    {
        IEnumerable<Arac> sonuc = araclar;

        if (minFiyat.HasValue)
        {
            sonuc = sonuc.Where(a => a.SatisFiyati >= minFiyat.Value);
        }
        if (maxFiyat.HasValue)
        {
            sonuc = sonuc.Where(a => a.SatisFiyati <= maxFiyat.Value);
        }

        sonuc = sirala switch
        {
            "fiyat-artan" => sonuc.OrderBy(a => a.SatisFiyati),
            "fiyat-azalan" => sonuc.OrderByDescending(a => a.SatisFiyati),
            "yil-yeni" => sonuc.OrderByDescending(a => a.Yil),
            "km-az" => sonuc.OrderBy(a => a.Kilometre),
            "marka" => sonuc.OrderBy(a => a.Marka).ThenBy(a => a.ModelAdi),
            _ => sonuc.OrderByDescending(a => a.EklenmeTarihi).ThenByDescending(a => a.Id) // en yeni eklenen üstte
        };

        return sonuc.ToList();
    }

    // GET: /Araclar/Detay/5
    public async Task<IActionResult> Detay(int id)
    {
        var arac = await _db.Araclar.AsNoTracking()
            .Include(a => a.Satislar).ThenInclude(s => s.Musteri)
            .Include(a => a.Talepler).ThenInclude(t => t.Kullanici)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (arac == null)
        {
            return NotFound();
        }
        return View(arac);
    }

    // GET: /Araclar/Ekle  → boş EKLEME formu
    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new Arac());
    }

    // POST: /Araclar/Ekle  → formu kaydeder
    [HttpPost]
    public async Task<IActionResult> Ekle(Arac form)
    {
        await OzelKontroller(form);

        if (!ModelState.IsValid)
        {
            return View(form); // hatalarla birlikte formu tekrar göster
        }

        // Formdan sadece izin verdiğimiz alanları alıyoruz.
        var arac = new Arac { EklenmeTarihi = DateTime.Now };
        FormuKopyala(form, arac);
        if (arac.Durum == AracDurumu.Satildi)
        {
            arac.Durum = AracDurumu.Stokta; // "Satıldı" durumu sadece satış kaydı ile oluşur
        }

        _db.Araclar.Add(arac);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{arac.Baslik} başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Araclar/Duzenle/5  → dolu GÜNCELLEME formu
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var arac = await _db.Araclar.FindAsync(id);
        if (arac == null)
        {
            return NotFound();
        }
        return View(arac);
    }

    // POST: /Araclar/Duzenle/5
    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, Arac form)
    {
        var arac = await _db.Araclar.FindAsync(id);
        if (arac == null)
        {
            return NotFound();
        }

        await OzelKontroller(form, id);

        var satisVar = await _db.Satislar.AnyAsync(s => s.AracId == id);
        if (satisVar && form.Durum != AracDurumu.Satildi)
        {
            ModelState.AddModelError(nameof(Arac.Durum), "Bu aracın satış kaydı var. Durumu değiştirmek için önce satış kaydını silin.");
        }
        if (!satisVar && form.Durum == AracDurumu.Satildi)
        {
            ModelState.AddModelError(nameof(Arac.Durum), "Aracı satıldı yapmak için Satışlar bölümünden satış kaydı oluşturun.");
        }

        if (!ModelState.IsValid)
        {
            form.Id = id;
            return View(form);
        }

        FormuKopyala(form, arac);
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{arac.Baslik} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Araclar/Sil/5  → SİLME (onay penceresinden gelir)
    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        var arac = await _db.Araclar.FindAsync(id);
        if (arac == null)
        {
            return NotFound();
        }

        if (await _db.Satislar.AnyAsync(s => s.AracId == id))
        {
            TempData["Hata"] = $"{arac.Baslik} silinemedi: bu araca ait satış kaydı var. Önce satış kaydını silin.";
            return RedirectToAction(nameof(Index));
        }

        _db.Araclar.Remove(arac); // araca ait talepler de birlikte silinir (Cascade)
        await _db.SaveChangesAsync();

        TempData["Basari"] = $"{arac.Baslik} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // ---------- Yardımcı metotlar ----------

    /// <summary>Model üzerindeki [Required], [Range] gibi kurallara ek iş kuralları.</summary>
    private async Task OzelKontroller(Arac form, int id = 0)
    {
        // Aynı plaka iki araçta olamaz (boşluklar ve büyük/küçük harf fark etmez: "34vm963" = "34 VM 963")
        if (!string.IsNullOrWhiteSpace(form.Plaka))
        {
            var yeniPlaka = PlakaSade(form.Plaka);
            var digerPlakalar = await _db.Araclar.AsNoTracking()
                .Where(a => a.Id != id && a.Plaka != null)
                .Select(a => a.Plaka!)
                .ToListAsync();
            if (digerPlakalar.Any(p => PlakaSade(p) == yeniPlaka))
            {
                ModelState.AddModelError(nameof(Arac.Plaka), "Bu plakayla kayıtlı başka bir araç var.");
            }
        }

        if (form.Yil > DateTime.Today.Year + 1)
        {
            ModelState.AddModelError(nameof(Arac.Yil), $"Model yılı en fazla {DateTime.Today.Year + 1} olabilir.");
        }
        if (!string.IsNullOrEmpty(form.YakitTipi) && !Sabitler.YakitTipleri.Contains(form.YakitTipi))
        {
            ModelState.AddModelError(nameof(Arac.YakitTipi), "Listeden bir yakıt tipi seçiniz.");
        }
        if (!string.IsNullOrEmpty(form.VitesTipi) && !Sabitler.VitesTipleri.Contains(form.VitesTipi))
        {
            ModelState.AddModelError(nameof(Arac.VitesTipi), "Listeden bir vites tipi seçiniz.");
        }
        if (!string.IsNullOrWhiteSpace(form.ResimUrl) &&
            !form.ResimUrl.StartsWith("http://") && !form.ResimUrl.StartsWith("https://") && !form.ResimUrl.StartsWith("/"))
        {
            ModelState.AddModelError(nameof(Arac.ResimUrl), "Resim adresi http://, https:// ya da / ile başlamalıdır.");
        }
    }

    private static string PlakaSade(string plaka) => plaka.Replace(" ", "").ToUpperInvariant();

    private static void FormuKopyala(Arac form, Arac hedef)
    {
        hedef.Marka = form.Marka.Trim();
        hedef.ModelAdi = form.ModelAdi.Trim();
        hedef.Yil = form.Yil;
        hedef.Kilometre = form.Kilometre;
        hedef.YakitTipi = form.YakitTipi;
        hedef.VitesTipi = form.VitesTipi;
        hedef.Renk = form.Renk.Trim();
        hedef.Plaka = string.IsNullOrWhiteSpace(form.Plaka) ? null : form.Plaka.Trim().ToUpperInvariant();
        hedef.AlisFiyati = form.AlisFiyati;
        hedef.SatisFiyati = form.SatisFiyati;
        hedef.Durum = form.Durum;
        hedef.ResimUrl = string.IsNullOrWhiteSpace(form.ResimUrl) ? null : form.ResimUrl.Trim();
        hedef.Aciklama = string.IsNullOrWhiteSpace(form.Aciklama) ? null : form.Aciklama.Trim();
    }

    // POST: /Araclar/ResimYukle  → bilgisayardan araç fotoğrafı yükleme (11. hafta)
    // Formda dosya seçilince site.js (bölüm 13) dosyayı buraya multipart/form-data olarak gönderir.
    // Dosya wwwroot/img/araclar/yuklenen klasörüne rastgele (Guid) bir adla kaydedilir.
    // Veritabanına resmin kendisi değil, sadece adresi (ResimUrl) yazılır.
    [HttpPost]
    public async Task<IActionResult> ResimYukle(IFormFile? dosya, [FromServices] IWebHostEnvironment ortam)
    {
        if (dosya == null || dosya.Length == 0)
            return BadRequest(new { hata = "Bir fotoğraf seçin." });

        var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
        if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png")
            return BadRequest(new { hata = "Yalnızca JPG ya da PNG fotoğraf yüklenebilir." });

        if (dosya.Length > 2 * 1024 * 1024)
            return BadRequest(new { hata = "Fotoğraf en fazla 2 MB olabilir." });

        // Uzantısı değiştirilmiş sahte dosyaları engellemek için dosyanın ilk baytlarına bakılır
        // (JPG dosyaları FF D8 FF, PNG dosyaları 89 50 4E 47 ile başlar).
        var bas = new byte[4];
        await using (var okuma = dosya.OpenReadStream())
            await okuma.ReadAsync(bas.AsMemory(0, 4));
        bool jpg = bas[0] == 0xFF && bas[1] == 0xD8 && bas[2] == 0xFF;
        bool png = bas[0] == 0x89 && bas[1] == 0x50 && bas[2] == 0x4E && bas[3] == 0x47;
        if (!jpg && !png)
            return BadRequest(new { hata = "Dosya geçerli bir JPG ya da PNG fotoğrafı değil." });

        // Gönderilen dosya adı hiç kullanılmaz; yeni ad Guid'den üretilir.
        var klasor = Path.Combine(ortam.WebRootPath, "img", "araclar", "yuklenen");
        Directory.CreateDirectory(klasor);
        var dosyaAdi = Guid.NewGuid().ToString("N") + (png ? ".png" : ".jpg");
        await using (var yazma = System.IO.File.Create(Path.Combine(klasor, dosyaAdi)))
            await dosya.CopyToAsync(yazma);

        return Json(new { adres = "/img/araclar/yuklenen/" + dosyaAdi });
    }
}
