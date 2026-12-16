using System.ComponentModel.DataAnnotations;

namespace VMotors.Models;

// ViewModel: Bir ekranın ihtiyaç duyduğu veriyi taşıyan sınıftır.
// Veritabanı tablosu değildir; sadece Controller ile View arasında veri taşır.

// ---------------- HESAP ----------------

public class GirisViewModel
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }

    public string? DonusAdresi { get; set; }
}

public class KayitViewModel
{
    // Siteden "Talep Et" butonuyla gelindiyse kayıttan sonra dönülecek adres
    public string? DonusAdresi { get; set; }

    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad soyad 3-60 karakter olmalıdır.")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = "";

    [Display(Name = "Telefon")]
    [RegularExpression(@"^[0-9 +()\-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz (en az 10 rakam).")]
    public string? Telefon { get; set; }

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunludur.")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Şifre (Tekrar)")]
    [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
    [Compare(nameof(Sifre), ErrorMessage = "Şifreler birbiriyle aynı değil.")]
    [DataType(DataType.Password)]
    public string SifreTekrar { get; set; } = "";
}

public class ProfilViewModel
{
    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad soyad 3-60 karakter olmalıdır.")]
    public string AdSoyad { get; set; } = "";

    // Sadece ekranda göstermek için; e-posta değiştirilemez.
    public string? Email { get; set; }
    public string? Rol { get; set; }
    public DateTime KayitTarihi { get; set; }

    [Display(Name = "Telefon")]
    [RegularExpression(@"^[0-9 +()\-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz (en az 10 rakam).")]
    public string? Telefon { get; set; }

    [Display(Name = "Mevcut Şifre")]
    [DataType(DataType.Password)]
    public string? MevcutSifre { get; set; }

    [Display(Name = "Yeni Şifre")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Yeni şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string? YeniSifre { get; set; }

    [Display(Name = "Yeni Şifre (Tekrar)")]
    [Compare(nameof(YeniSifre), ErrorMessage = "Yeni şifreler birbiriyle aynı değil.")]
    [DataType(DataType.Password)]
    public string? YeniSifreTekrar { get; set; }
}

// ---------------- KULLANICI YÖNETİMİ (ADMIN) ----------------

public class KullaniciFormViewModel
{
    public int Id { get; set; }

    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad zorunludur.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "Ad soyad 3-60 karakter olmalıdır.")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email { get; set; } = "";

    [Display(Name = "Telefon")]
    [RegularExpression(@"^[0-9 +()\-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası giriniz (en az 10 rakam).")]
    public string? Telefon { get; set; }

    [Display(Name = "Rol")]
    [Required(ErrorMessage = "Rol seçiniz.")]
    public string Rol { get; set; } = Roller.Kullanici;

    // Yeni kullanıcıda zorunlu, güncellemede boş bırakılırsa şifre değişmez.
    [Display(Name = "Şifre")]
    [StringLength(50, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    public string? Sifre { get; set; }
}

// ---------------- ARAÇ LİSTELERİ (ADMIN TABLOSU + KULLANICI GALERİSİ) ----------------

public class AracListeViewModel
{
    public List<Arac> Araclar { get; set; } = new();

    // Filtre alanları (formda seçilen değerler ekranda kalsın diye geri gönderilir)
    public string? Arama { get; set; }
    public AracDurumu? Durum { get; set; }
    public string? Yakit { get; set; }
    public string? Vites { get; set; }
    public decimal? MinFiyat { get; set; }
    public decimal? MaxFiyat { get; set; }
    public string? Sirala { get; set; }

    public int ToplamKayit { get; set; }
}

// ---------------- SATIŞ LİSTESİ ----------------

public class SatisListeViewModel
{
    public List<Satis> Satislar { get; set; } = new();
    public string? Arama { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public decimal ToplamCiro { get; set; }
    public decimal ToplamKar { get; set; }
}

// ---------------- KULLANICI TALEBİ ----------------

public class TalepFormViewModel
{
    public int Id { get; set; }

    public int AracId { get; set; }

    [Display(Name = "Talep Tipi")]
    [Required(ErrorMessage = "Talep tipi seçiniz.")]
    public string TalepTipi { get; set; } = "";

    [Display(Name = "İstenen Tarih")]
    [DataType(DataType.Date)]
    public DateTime? IstenenTarih { get; set; }

    [Display(Name = "Mesajınız")]
    [StringLength(500, ErrorMessage = "Mesaj en fazla 500 karakter olabilir.")]
    public string? Mesaj { get; set; }

    // Formun yanında araç bilgisini göstermek için (formdan gelmez, Controller doldurur)
    public Arac? Arac { get; set; }
}

// ---------------- HERKESE AÇIK SİTE ----------------

public class SiteAnaSayfaViewModel
{
    public int AracSayisi { get; set; }
    public List<Arac> OneCikanAraclar { get; set; } = new();
    public List<GrupOzeti> Markalar { get; set; } = new();
}

// ---------------- PANELLER ----------------

public class PanelViewModel
{
    public int ToplamArac { get; set; }
    public int StoktakiArac { get; set; }
    public int RezerveArac { get; set; }
    public int SatilanArac { get; set; }
    public int MusteriSayisi { get; set; }
    public int KullaniciSayisi { get; set; }
    public int BekleyenTalepSayisi { get; set; }

    public decimal ToplamCiro { get; set; }
    public decimal ToplamKar { get; set; }
    public decimal StokDegeri { get; set; }

    public List<Satis> SonSatislar { get; set; } = new();
    public List<Talep> BekleyenTalepler { get; set; } = new();
    public List<GrupOzeti> MarkaDagilimi { get; set; } = new();
}

public class KullaniciPanelViewModel
{
    public string AdSoyad { get; set; } = "";
    public int StoktakiArac { get; set; }
    public int ToplamTalep { get; set; }
    public int BekleyenTalep { get; set; }
    public int OnaylananTalep { get; set; }
    public List<Arac> YeniAraclar { get; set; } = new();
    public List<Talep> SonTalepler { get; set; } = new();
}

/// <summary>Raporlarda bir grubun (ay, marka, ödeme tipi...) özet satırı.</summary>
public class GrupOzeti
{
    public string Ad { get; set; } = "";
    public int Adet { get; set; }
    public decimal Ciro { get; set; }
    public decimal Kar { get; set; }
}

public class RaporViewModel
{
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }

    public int SatisAdedi { get; set; }
    public decimal ToplamCiro { get; set; }
    public decimal ToplamKar { get; set; }
    public decimal OrtalamaKar { get; set; }

    public List<GrupOzeti> AylikOzet { get; set; } = new();
    public List<GrupOzeti> MarkaOzeti { get; set; } = new();
    public List<GrupOzeti> OdemeOzeti { get; set; } = new();
    public List<Satis> Satislar { get; set; } = new();
}

// ---------------- TALEPLER (12. hafta) ----------------

/// <summary>
/// Talepler sayfasındaki durum düğmelerinde görünen sayılar.
/// 12. haftadaki OrderStatsViewModel'in karşılığıdır: tablo değildir, sayılar her açılışta Count() ile hesaplanır.
/// </summary>
public class TalepOzetiViewModel
{
    public int Toplam { get; set; }
    public int Beklemede { get; set; }
    public int Onaylandi { get; set; }
    public int Reddedildi { get; set; }
    public int Iptal { get; set; }

    /// <summary>Bir durumun düğmesinde gösterilecek sayı.</summary>
    public int Sayi(TalepDurumu durum) => durum switch
    {
        TalepDurumu.Beklemede => Beklemede,
        TalepDurumu.Onaylandi => Onaylandi,
        TalepDurumu.Reddedildi => Reddedildi,
        _ => Iptal
    };
}
