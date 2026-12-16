# VMotors - Oto Galeri Yönetim Sistemi

CIF205 Web Design and Programming dersi **Proje 3** için hazırlanmıştır.
Galerideki araç stoklarının, müşteri bilgilerinin ve satışların yönetildiği; kullanıcıların araçları
inceleyip talep (başvuru) oluşturabildiği bir ASP.NET MVC web uygulamasıdır.

## Kullanılan teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Uygulama | ASP.NET Core MVC (.NET 8), C# |
| Görünüm (View) | Razor (.cshtml), HTML5, Bootstrap 5.3 (koyu tema), Bootstrap Icons |
| Harici CSS | `wwwroot/css/site.css` |
| Harici JavaScript | `wwwroot/js/site.js` |
| Veritabanı | SQLite + Entity Framework Core (tek dosya: `vmotors.db`) |
| Giriş / Yetki | Çerez (cookie) tabanlı kimlik doğrulama, roller: `Admin`, `Kullanici` |

## Çalıştırma (macOS + VS Code)

1. .NET 8 SDK kurulu olmalı. Kontrol: `dotnet --version`
2. VS Code'da **VMotors** klasörünü aç (File > Open Folder).
3. Terminali aç (Terminal > New Terminal) ve şunu yaz:

   ```bash
   dotnet run
   ```

4. Tarayıcıda <http://localhost:5080> adresini aç.

Proje, örnek kayıtları yüklenmiş hazır bir `vmotors.db` dosyasıyla gelir. Dosya yoksa ilk çalıştırmada kendiliğinden oluşur ve örnek kayıtlar eklenir.
**Veritabanını sıfırlamak için** uygulamayı durdur (Ctrl + C), `vmotors.db` dosyasını sil, tekrar `dotnet run` yaz.

## Örnek hesaplar

| Rol | E-posta | Şifre |
| --- | --- | --- |
| Admin | admin@vmotors.com | Admin123! |
| Kullanıcı | osman@vmotors.com | Kullanici123! |
| Kullanıcı | ahmet@vmotors.com | Kullanici123! |
| Kullanıcı | mehmethan@vmotors.com | Kullanici123! |
| Kullanıcı | tuna@vmotors.com | Kullanici123! |

Giriş sayfasındaki "Admin olarak doldur" butonu admin bilgilerini forma yazar. Kullanıcı hesabı ise yanındaki
listeden seçilir (Osman, Ahmet, Mehmethan, Tuna; varsayılan Ahmet): listeden kişi seçilince form hemen dolar.

## Herkese açık site ve yönetim paneli

Uygulama iki bölümden oluşur:

| Bölüm | Kim görür | Sayfalar | Şablon |
| --- | --- | --- | --- |
| **Site** | Herkes (giriş gerekmez) | Ana sayfa (`/`), Araçlar (`/Galeri`), araç detayı (`/Galeri/Detay/5`) | `Views/Shared/_SiteLayout.cshtml` (üst menü) |
| **Panel** | Giriş yapanlar | Admin: yönetim paneli; Kullanıcı: Panelim, Taleplerim, Profil | `Views/Shared/_Layout.cshtml` (yan menü) |

- Ziyaretçi siteyi gezer, araçları arar ve inceler. Bir araçta "Test Sürüşü Talep Et" gibi bir butona basınca
  **Kayıt Ol** sayfasına gider; kayıttan sonra doğrudan o aracın talep formu açılır (`returnUrl`).
- Giriş yapan kişi `Home/Panelim` adresine gider: Admin yönetim paneline, Kullanıcı kendi paneline yönlenir.
- Giriş yapmadan yönetim sayfalarından birine (`/Araclar` gibi) gidilirse giriş sayfası açılır.

## Admin bildirimleri

Kullanıcı bir işlem yaptığında admine bildirim gider:

| Kullanıcının işlemi | Bildirim |
| --- | --- |
| Talep oluşturma (test sürüşü, satın alma, fiyat teklifi) | Yeni talep |
| Beklemedeki talebi güncelleme | Talep güncellendi |
| Talebi iptal etme | Talep iptal edildi |
| Talebi listesinden silme | Talep silindi |
| Siteden kayıt olma | Yeni üye |

- Admin hangi sayfadaysa sağ altta bir **kutucuk** çıkar (Bootstrap toast). Sayfa yenilemeye gerek yoktur:
  `site.js` 10 saniyede bir `/Bildirimler/Yeni` adresine sorar (fetch, JSON). Pencere arkadayken sormaz;
  admin pencereye dönünce hemen sorar, böylece kutucuk kimse görmeden kapanmaz.
- Yan menüdeki **Bildirimler** bağlantısında okunmamış bildirim sayısı görünür. Kutucuktaki "Görüntüle"
  bildirimi okundu yapar ve ilgili sayfayı (ör. bekleyen talepler) açar.
- Sunumda göstermek için iki pencere açın (biri gizli pencere): birinde Admin, diğerinde Kullanıcı olarak
  girin. Kullanıcı talep oluşturduğunda admin penceresinde kutucuk çıkar.
- Bildirimler `Bildirimler` tablosunda tutulur. Eski bir `vmotors.db` dosyasında bu tablo yoksa
  uygulama açılırken `Program.cs` tabloyu kendisi ekler.
- **Talepler** sayfasındaki durum düğmelerinde her durumdan kaç talep olduğu yazar (Tümü, Beklemede,
  Onaylandı, Reddedildi, İptal Edildi). Sayılar `TaleplerController` içinde `Count()` ile hesaplanır ve
  `TalepOzetiViewModel` ile sayfaya taşınır.

## Klasör yapısı

```
VMotors/
├── Program.cs              Uygulamanın başladığı yer: servisler, giriş ayarı, adres kalıbı
├── appsettings.json        Veritabanı bağlantı cümlesi
├── Models/                 Veri sınıfları (M)
│   ├── Arac.cs, Musteri.cs, Satis.cs, Talep.cs, Kullanici.cs, Bildirim.cs
│   ├── Sabitler.cs         Açılır liste seçenekleri (yakıt, vites, ödeme, talep tipi)
│   └── ViewModels.cs       Ekranlara özel veri taşıyan sınıflar
├── Data/
│   ├── VMotorsContext.cs   Entity Framework bağlamı (tablolar ve ilişkiler)
│   └── OrnekVeri.cs        İlk açılışta eklenen örnek kayıtlar
├── Controllers/            İstekleri karşılayan sınıflar (C)
│   ├── HesapController     Giriş, kayıt, çıkış, profil
│   ├── HomeController      Site ana sayfası + Panelim (role göre yönlendirme)
│   ├── PanelController     Admin paneli + satış raporu
│   ├── AraclarController   Araç CRUD (Admin)
│   ├── MusterilerController Müşteri CRUD (Admin)
│   ├── SatislarController  Satış CRUD + kâr hesabı (Admin)
│   ├── TaleplerController  Talepleri yanıtlama / silme (Admin)
│   ├── BildirimlerController Kullanıcı işlemlerinden gelen bildirimler (Admin)
│   ├── KullanicilarController Kullanıcı ve rol yönetimi (Admin)
│   ├── GaleriController    Araç vitrini, kart yapısı (herkese açık)
│   └── TaleplerimController Kullanıcının kendi talepleri (Kullanıcı)
├── Views/                  Ekranlar (V) - her controller için bir klasör
│   └── Shared/             _SiteLayout (site, üst menü) ve _Layout (panel, yan menü)
├── Helpers/
│   ├── Arama.cs            Listelerdeki ortak arama (Türkçe harfler, birden çok kelime)
│   ├── Bicim.cs            Para / tarih biçimi, durum rozeti renkleri
│   ├── BildirimYardimcisi.cs Admine bildirim ekleme
│   └── SifreYardimcisi.cs  Şifre özetleme (hash) ve doğrulama
└── wwwroot/                Tarayıcıya giden sabit dosyalar
    ├── css/site.css        Harici CSS
    ├── js/site.js          Harici JavaScript
    ├── img/                logo.svg, arac.svg (resmi olmayan araçlar için hazır çizim)
    │   └── araclar/        Örnek araçların fotoğrafları (kaynak: KAYNAK.txt)
    │       └── yuklenen/   Admin'in bilgisayardan yüklediği fotoğraflar (ilk yüklemede oluşur)
    ├── fonts/              Yazı tipleri (Bodoni Moda, Manrope)
    └── lib/                Bootstrap ve Bootstrap Icons'un yerel kopyaları (internet gerekmez)
```

## Roller ve yetkiler

| İşlem | Admin | Kullanıcı |
| --- | :---: | :---: |
| Araç / müşteri / satış ekleme, düzenleme, silme | ✔ | ✘ |
| Alış fiyatı ve kârı görme | ✔ | ✘ |
| Satış raporu | ✔ | ✘ |
| Kullanıcı ve rol yönetimi | ✔ | ✘ |
| Talepleri onaylama / reddetme | ✔ | ✘ |
| Bildirimleri görme | ✔ | ✘ |
| Araç galerisini görme, arama ve filtreleme | ✔ | ✔ (giriş yapmadan da) |
| Talep oluşturma, kendi talebini düzenleme / iptal etme | ✘ | ✔ |
| Kendi profilini ve şifresini güncelleme | ✔ | ✔ |

## İş kuralları

- **Kâr = Satış tutarı − Aracın alış fiyatı.** Veritabanında saklanmaz, her seferinde hesaplanır.
- Satış kaydı eklenince araç **Satıldı** olur; satış silinince araç tekrar **Stokta** olur.
- Satışı olan araç ya da müşteri silinemez (önce satış kaydı silinmelidir).
- Aynı plakayla ikinci araç, aynı telefonla ikinci müşteri kaydedilemez.
- Satın alma talebi onaylanınca araç **Rezerve** olur.
- Kullanıcı yalnızca **kendi** taleplerini görür; yalnızca **Beklemede** olan talebini düzenleyebilir.
- Sistemde en az bir admin kalmak zorundadır; admin kendi hesabını silemez.

## Araç fotoğrafları

Örnek 28 aracın fotoğrafı `wwwroot/img/araclar/` klasöründedir; internet olmadan da görünür.

Araç ekleme ve düzenleme formunda fotoğraf iki yoldan verilir:

1. **Bilgisayardan yükleme:** "Ya da bilgisayardan fotoğraf yükleyin" alanından bir dosya seçilir. Yalnızca
   JPG ya da PNG, en fazla 2 MB kabul edilir; dosyanın gerçekten resim olup olmadığına da bakılır.
   `site.js` dosyayı `/Araclar/ResimYukle` adresine gönderir; dosya `wwwroot/img/araclar/yuklenen/`
   klasörüne rastgele (Guid) bir adla kaydedilir, adresi "Resim Adresi" kutusuna yazılır ve önizleme
   gösterilir. Araç kaydedilince veritabanına fotoğrafın kendisi değil, yalnızca adresi yazılır.
2. **Adres yazma:** "Resim Adresi" alanına bir internet adresi (`https://...`) ya da proje içindeki bir
   dosyanın yolu (`/img/araclar/dosya.jpg`) yazılır; adres `http://`, `https://` ya da `/` ile başlamalıdır.

Alan boş bırakılırsa ya da resim yüklenemezse hazır çizim (`arac.svg`) gösterilir.

## Tasarım

- Koyu "gece showroom'u" teması: Bootstrap'in koyu modu (`data-bs-theme="dark"`) üzerine `site.css` içindeki
  renk değişkenleri (`--vm-altin`, `--vm-gece` ...) ile kuruldu.
- Menü solda sabit durur; 992 pikselden dar ekranlarda üstteki butonla açılır (Bootstrap `offcanvas-lg`).
- Giriş ve kayıt formları sayfanın ortasında, sade bir kart içinde açılır.
- Galerinin en üstünde "vitrindeki araç" büyük fotoğrafla öne çıkarılır (filtre uygulanmadığında).
- Örnek veride 28 araç var (25'i satışta): vitrinden sonra kalan 24 araç 3'lü ve 2'li ızgarayı tam doldurur.
  Bir araç satılınca ya da filtre uygulanınca son sıra eksik kalırsa boş yere "Aradığınız aracı bulamadınız mı?" kartı konur.
- Yazı tipleri, simgeler ve Bootstrap proje klasöründedir; sunum sırasında internet gerekmez.
