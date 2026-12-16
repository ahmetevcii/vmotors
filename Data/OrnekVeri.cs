using VMotors.Helpers;
using VMotors.Models;

namespace VMotors.Data;

/// <summary>Veritabanı boşsa sunumda kullanılacak örnek kayıtları ekler.</summary>
public static class OrnekVeri
{
    public static void Doldur(VMotorsContext db)
    {
        if (db.Kullanicilar.Any())
        {
            return; // Daha önce doldurulmuş, tekrar ekleme.
        }

        // ----- Kullanıcılar -----
        var admin = new Kullanici
        {
            AdSoyad = "Alkın Turpçu",
            Email = "admin@vmotors.com",
            SifreHash = SifreYardimcisi.Hashle("Admin123!"),
            Telefon = "0322 555 00 01",
            Rol = Roller.Admin
        };
        // Ekip arkadaşlarımız "Kullanıcı" rolünde örnek hesaplar olarak eklenir (şifre hepsinde aynı).
        var kullanici1 = OrnekKullanici("Osman", "osman@vmotors.com", "0532 111 22 33");
        var kullanici2 = OrnekKullanici("Ahmet", "ahmet@vmotors.com", "0533 444 55 66");
        var kullanici3 = OrnekKullanici("Mehmethan", "mehmethan@vmotors.com", "0535 777 88 99");
        var kullanici4 = OrnekKullanici("Tuna", "tuna@vmotors.com", "0536 222 33 44");
        db.Kullanicilar.AddRange(admin, kullanici1, kullanici2, kullanici3, kullanici4);

        // ----- Araçlar -----
        // Fotoğraflar wwwroot/img/araclar klasöründedir (internet gerekmez).
        var araclar = new List<Arac>
        {
            new() { Marka = "Ferrari", ModelAdi = "LaFerrari", Yil = 2015, Kilometre = 6200, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Kırmızı", Plaka = "34 VM 963", AlisFiyati = 210000000, SatisFiyati = 228000000, ResimUrl = "/img/araclar/laferrari.jpg", Aciklama = "6.3 V12 hibrit, 963 beygir. 499 adet üretildi; Ferrari Classiche sertifikalı." },
            new() { Marka = "Bugatti", ModelAdi = "Chiron", Yil = 2021, Kilometre = 2400, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Mavi", Plaka = "34 VM 016", AlisFiyati = 185000000, SatisFiyati = 198000000, ResimUrl = "/img/araclar/bugatti-chiron.jpg", Aciklama = "8.0 W16 dört turbo, 1.500 beygir. İki renkli gövde, tek kullanıcı." },
            new() { Marka = "Pagani", ModelAdi = "Huayra Roadster BC", Yil = 2020, Kilometre = 1800, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Lacivert", Plaka = "34 VM 040", AlisFiyati = 172000000, SatisFiyati = 186000000, ResimUrl = "/img/araclar/pagani-huayra.jpg", Aciklama = "AMG yapımı 6.0 V12. Açık karbon gövde, 40 adetlik sınırlı üretim." },
            new() { Marka = "Koenigsegg", ModelAdi = "Jesko", Yil = 2023, Kilometre = 900, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Beyaz", Plaka = "34 VM 001", AlisFiyati = 148000000, SatisFiyati = 162000000, ResimUrl = "/img/araclar/koenigsegg-jesko.jpg", Aciklama = "5.0 V8 çift turbo, 1.600 beygir. Dünyada 125 adet üretildi; karbon gövde, aktif arka kanat." },
            new() { Marka = "Ferrari", ModelAdi = "Daytona SP3", Yil = 2023, Kilometre = 600, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Kırmızı", Plaka = "34 VM 599", AlisFiyati = 135000000, SatisFiyati = 147000000, ResimUrl = "/img/araclar/ferrari-daytona-sp3.jpg", Aciklama = "Icona serisi, 6.5 V12 atmosferik. Çıkarılabilir tavan, 599 adetlik üretim." },
            new() { Marka = "Mercedes-AMG", ModelAdi = "One", Yil = 2023, Kilometre = 350, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Gümüş", Plaka = "34 VM 275", AlisFiyati = 168000000, SatisFiyati = 182000000, ResimUrl = "/img/araclar/mercedes-amg-one.jpg", Aciklama = "Formula 1 motoru, 1.063 beygir. 275 adet üretildi." },
            new() { Marka = "McLaren", ModelAdi = "Senna", Yil = 2019, Kilometre = 3100, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Turuncu", Plaka = "34 VM 800", AlisFiyati = 78000000, SatisFiyati = 85000000, ResimUrl = "/img/araclar/mclaren-senna.jpg", Aciklama = "4.0 V8 çift turbo, 800 beygir. Pist odaklı aerodinamik, karbon monokok." },
            new() { Marka = "Porsche", ModelAdi = "918 Spyder", Yil = 2015, Kilometre = 9400, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Gümüş", Plaka = "34 VM 918", AlisFiyati = 92000000, SatisFiyati = 99500000, ResimUrl = "/img/araclar/porsche-918.jpg", Aciklama = "Weissach paketi. 4.6 V8 ve iki elektrik motoru, 887 beygir." },
            new() { Marka = "Lamborghini", ModelAdi = "Revuelto", Yil = 2024, Kilometre = 1100, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Beyaz", Plaka = "34 VM 015", AlisFiyati = 58000000, SatisFiyati = 63500000, ResimUrl = "/img/araclar/lamborghini-revuelto.jpg", Aciklama = "6.5 V12 plug-in hibrit, 1.015 beygir. Garantisi devam ediyor." },
            new() { Marka = "Rolls-Royce", ModelAdi = "Phantom", Yil = 2019, Kilometre = 18000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Gri", Plaka = "34 VM 008", AlisFiyati = 52000000, SatisFiyati = 57000000, ResimUrl = "/img/araclar/rolls-royce-phantom.jpg", Aciklama = "6.75 V12. Yıldızlı tavan, arka koltuk masası, özel şoför paketi." },
            new() { Marka = "Ferrari", ModelAdi = "Purosangue", Yil = 2024, Kilometre = 3500, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Gri", Plaka = "34 VM 725", AlisFiyati = 49000000, SatisFiyati = 54000000, ResimUrl = "/img/araclar/ferrari-purosangue.jpg", Aciklama = "6.5 V12 atmosferik, 725 beygir. Dört kapı, dört koltuk." },
            new() { Marka = "Ferrari", ModelAdi = "SF90 Stradale", Yil = 2021, Kilometre = 5200, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Kırmızı", Plaka = "34 VM 090", AlisFiyati = 46000000, SatisFiyati = 50500000, ResimUrl = "/img/araclar/ferrari-sf90.jpg", Aciklama = "4.0 V8 plug-in hibrit, 1.000 beygir. Assetto Fiorano paketi." },
            new() { Marka = "Rolls-Royce", ModelAdi = "Cullinan", Yil = 2019, Kilometre = 26000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Beyaz", Plaka = "34 VM 675", AlisFiyati = 44000000, SatisFiyati = 48500000, ResimUrl = "/img/araclar/rolls-royce-cullinan.jpg", Aciklama = "6.75 V12, dört çeker. Arka bagaj oturma grubu, lambswool halılar." },
            new() { Marka = "Rolls-Royce", ModelAdi = "Spectre", Yil = 2024, Kilometre = 2000, YakitTipi = "Elektrik", VitesTipi = "Otomatik", Renk = "Lacivert", Plaka = "34 VM 584", AlisFiyati = 41000000, SatisFiyati = 45000000, ResimUrl = "/img/araclar/rolls-royce-spectre.jpg", Aciklama = "Markanın ilk elektrikli modeli. Çift motor, 584 beygir, 520 km menzil." },
            new() { Marka = "Ferrari", ModelAdi = "812 Superfast", Yil = 2019, Kilometre = 11000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Gri", Plaka = "34 VM 812", AlisFiyati = 38000000, SatisFiyati = 42000000, ResimUrl = "/img/araclar/ferrari-812.jpg", Aciklama = "6.5 V12 atmosferik, 800 beygir. Karbon iç paket, yetkili servis bakımlı." },
            new() { Marka = "Lamborghini", ModelAdi = "Aventador S", Yil = 2018, Kilometre = 14000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Kırmızı", Plaka = "34 VM 740", AlisFiyati = 34000000, SatisFiyati = 37500000, ResimUrl = "/img/araclar/lamborghini-aventador.jpg", Aciklama = "6.5 V12, 740 beygir. Dört tekerlekten yönlendirme, hatasız." },
            new() { Marka = "McLaren", ModelAdi = "720S", Yil = 2018, Kilometre = 16000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Turuncu", Plaka = "34 VM 720", AlisFiyati = 24000000, SatisFiyati = 26800000, ResimUrl = "/img/araclar/mclaren-720s.jpg", Aciklama = "4.0 V8 çift turbo, 720 beygir. Performance paket, kelebek kapılar." },
            new() { Marka = "Porsche", ModelAdi = "911 GT3", Yil = 2022, Kilometre = 7800, YakitTipi = "Benzin", VitesTipi = "Manuel", Renk = "Beyaz", Plaka = "34 VM 992", AlisFiyati = 17500000, SatisFiyati = 19400000, ResimUrl = "/img/araclar/porsche-911-gt3.jpg", Aciklama = "4.0 atmosferik, 510 beygir. 6 ileri manuel, Clubsport paketi." },
            new() { Marka = "Aston Martin", ModelAdi = "DBS Superleggera", Yil = 2018, Kilometre = 21000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Gri", Plaka = "34 VM 007", AlisFiyati = 26000000, SatisFiyati = 28500000, ResimUrl = "/img/araclar/aston-martin-dbs.jpg", Aciklama = "5.2 V12 çift turbo, 725 beygir. Karbon seramik frenler." },
            new() { Marka = "Audi", ModelAdi = "R8 V10 Performance", Yil = 2020, Kilometre = 19000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Beyaz", Plaka = "34 VM 620", AlisFiyati = 14000000, SatisFiyati = 15600000, ResimUrl = "/img/araclar/audi-r8.jpg", Aciklama = "5.2 V10 atmosferik, 620 beygir. Quattro, lazer farlar." },
            new() { Marka = "Rolls-Royce", ModelAdi = "Dawn", Yil = 2019, Kilometre = 15000, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Gri", Plaka = "34 VM 660", AlisFiyati = 33000000, SatisFiyati = 36000000, ResimUrl = "/img/araclar/rolls-royce-dawn.jpg", Aciklama = "6.6 V12, açılır tavan. İki renkli gövde, Bespoke ses sistemi." },
            // Galeri ızgarası tam dolsun diye eklenen araçlar (sona eklendi; satış ve talep örnekleri sıra numarasıyla araç seçtiği için yerleri değişmesin)
            new() { Marka = "Aston Martin", ModelAdi = "Valkyrie", Yil = 2023, Kilometre = 1400, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Yeşil", Plaka = "34 VM 150", AlisFiyati = 132000000, SatisFiyati = 145000000, ResimUrl = "/img/araclar/aston-martin-valkyrie.jpg", Aciklama = "6.5 V12 ve elektrik motoru, 1.160 beygir. Adrian Newey tasarımı, 150 adet üretildi." },
            new() { Marka = "Ford", ModelAdi = "GT", Yil = 2017, Kilometre = 4800, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Sarı", Plaka = "34 VM 647", AlisFiyati = 62000000, SatisFiyati = 68500000, ResimUrl = "/img/araclar/ford-gt.jpg", Aciklama = "3.5 V6 EcoBoost çift turbo, 647 beygir. Karbon gövde, Le Mans mirası." },
            new() { Marka = "Lamborghini", ModelAdi = "Urus Performante", Yil = 2023, Kilometre = 6500, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Sarı", Plaka = "34 VM 666", AlisFiyati = 30000000, SatisFiyati = 33500000, ResimUrl = "/img/araclar/lamborghini-urus.jpg", Aciklama = "4.0 V8 çift turbo, 666 beygir. Karbon kaput, Akrapovič egzoz." },
            new() { Marka = "Ferrari", ModelAdi = "296 GTB", Yil = 2023, Kilometre = 4100, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Siyah", Plaka = "34 VM 296", AlisFiyati = 28000000, SatisFiyati = 31000000, ResimUrl = "/img/araclar/ferrari-296-gtb.jpg", Aciklama = "3.0 V6 plug-in hibrit, 830 beygir. Elektrikle 25 km menzil, karbon iç paket." },
            new() { Marka = "Bentley", ModelAdi = "Continental GT Speed", Yil = 2025, Kilometre = 1900, YakitTipi = "Hibrit", VitesTipi = "Otomatik", Renk = "Mavi", Plaka = "34 VM 782", AlisFiyati = 24000000, SatisFiyati = 26500000, ResimUrl = "/img/araclar/bentley-continental-gt-speed.jpg", Aciklama = "4.0 V8 plug-in hibrit, 782 beygir. Mulliner iç döşeme, dört tekerlekten yönlendirme." },
            new() { Marka = "Mercedes-AMG", ModelAdi = "G 63", Yil = 2024, Kilometre = 8500, YakitTipi = "Benzin", VitesTipi = "Otomatik", Renk = "Mavi", Plaka = "34 VM 463", AlisFiyati = 20000000, SatisFiyati = 22400000, ResimUrl = "/img/araclar/mercedes-amg-g63.jpg", Aciklama = "4.0 V8 çift turbo, 585 beygir. Üç diferansiyel kilidi, Manufaktur boya." },
            new() { Marka = "Porsche", ModelAdi = "Taycan Turbo S", Yil = 2021, Kilometre = 12000, YakitTipi = "Elektrik", VitesTipi = "Otomatik", Renk = "Beyaz", Plaka = "34 VM 761", AlisFiyati = 11000000, SatisFiyati = 12600000, ResimUrl = "/img/araclar/porsche-taycan.jpg", Aciklama = "Çift elektrik motoru, 761 beygir. 800 volt mimari, hızlı şarj." }
        };
        // Listenin başındaki araç "en yeni eklenen" olsun diye eklenme tarihlerini sırayla veriyoruz.
        for (var i = 0; i < araclar.Count; i++)
        {
            araclar[i].EklenmeTarihi = DateTime.Now.AddDays(-i);
        }
        db.Araclar.AddRange(araclar);

        // ----- Müşteriler -----
        var musteriler = new List<Musteri>
        {
            new() { AdSoyad = "Mehmet Demir", Telefon = "0532 600 10 20", Email = "mehmet.demir@example.com", Sehir = "Adana", Adres = "Seyhan" },
            new() { AdSoyad = "Ayşe Çelik", Telefon = "0541 700 30 40", Email = "ayse.celik@example.com", Sehir = "Mersin", Adres = "Yenişehir" },
            new() { AdSoyad = "Burak Şahin", Telefon = "0555 800 50 60", Email = "burak.sahin@example.com", Sehir = "Adana", Adres = "Çukurova" },
            new() { AdSoyad = "Elif Arslan", Telefon = "0506 900 70 80", Sehir = "Gaziantep" },
            new() { AdSoyad = "Can Öztürk", Telefon = "0530 123 45 67", Email = "can.ozturk@example.com", Sehir = "Hatay" }
        };
        db.Musteriler.AddRange(musteriler);

        db.SaveChanges(); // Id değerleri oluşsun

        // ----- Satışlar (satılan araçların durumu "Satıldı" yapılır) -----
        SatisEkle(db, araclar[19], musteriler[0], DateTime.Today.AddDays(-75), 15400000, "Nakit");
        SatisEkle(db, araclar[20], musteriler[1], DateTime.Today.AddDays(-40), 35600000, "Kredi");
        SatisEkle(db, araclar[18], musteriler[2], DateTime.Today.AddDays(-12), 28200000, "Havale / EFT");

        // ----- Kullanıcı talepleri -----
        db.Talepler.AddRange(
            new Talep
            {
                AracId = araclar[0].Id,
                KullaniciId = kullanici1.Id,
                TalepTipi = Sabitler.TestSurusu,
                IstenenTarih = DateTime.Today.AddDays(3),
                Mesaj = "Hafta içi öğleden sonra uygun olur.",
                Durum = TalepDurumu.Beklemede
            },
            new Talep
            {
                AracId = araclar[4].Id,
                KullaniciId = kullanici1.Id,
                TalepTipi = "Fiyat Teklifi",
                Mesaj = "Nakit alımda indirim olur mu?",
                Durum = TalepDurumu.Onaylandi,
                AdminNotu = "Nakit ödemede 2.000.000 ₺ indirim yapabiliriz.",
                OlusturmaTarihi = DateTime.Now.AddDays(-5)
            },
            new Talep
            {
                AracId = araclar[7].Id,
                KullaniciId = kullanici2.Id,
                TalepTipi = Sabitler.SatinAlma,
                Mesaj = "Aracı satın almak istiyorum, takas mümkün mü?",
                Durum = TalepDurumu.Beklemede
            });

        db.SaveChanges();
    }

    private static Kullanici OrnekKullanici(string adSoyad, string email, string telefon)
    {
        return new Kullanici
        {
            AdSoyad = adSoyad,
            Email = email,
            SifreHash = SifreYardimcisi.Hashle("Kullanici123!"),
            Telefon = telefon,
            Rol = Roller.Kullanici
        };
    }

    private static void SatisEkle(VMotorsContext db, Arac arac, Musteri musteri, DateTime tarih, decimal tutar, string odeme)
    {
        arac.Durum = AracDurumu.Satildi;
        db.Satislar.Add(new Satis
        {
            AracId = arac.Id,
            MusteriId = musteri.Id,
            SatisTarihi = tarih,
            SatisTutari = tutar,
            OdemeTipi = odeme
        });
    }
}
