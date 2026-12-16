/* ==========================================================================
   VMotors - Projeye özel harici JavaScript dosyası
   Sayfalardaki küçük etkileşimleri yönetir. Her bölüm önce ilgili eleman
   sayfada var mı diye bakar; yoksa hiçbir şey yapmaz. Böylece tek dosya
   bütün sayfalarda sorunsuz çalışır.
   ========================================================================== */

document.addEventListener('DOMContentLoaded', function () {

    // 1250000 → "1.250.000 ₺"
    function paraYaz(sayi) {
        return Math.round(sayi).toLocaleString('tr-TR') + ' ₺';
    }

    // Kâr yazısını renklendirir: artı ise yeşil, eksi ise kırmızı
    function karRengi(eleman, kar) {
        eleman.classList.remove('text-success', 'text-danger');
        eleman.classList.add(kar >= 0 ? 'text-success' : 'text-danger');
    }

    /* ---------- 1) FORM KONTROLÜ (tarayıcı tarafı) ----------
       "needs-validation" sınıflı formlar gönderilmeden önce kontrol edilir.
       Hatalı alan varsa form gönderilmez ve Bootstrap'in hata yazıları görünür.
       Aynı kurallar sunucuda (C# tarafında) tekrar kontrol edilir. */
    document.querySelectorAll('form.needs-validation').forEach(function (form) {
        form.addEventListener('submit', function (olay) {
            if (!form.checkValidity()) {
                olay.preventDefault();
                olay.stopPropagation();
                var ilkHatali = form.querySelector(':invalid');
                if (ilkHatali) {
                    ilkHatali.focus();
                }
            }
            form.classList.add('was-validated');
        });
    });

    /* ---------- 2) SİLME ONAY PENCERESİ ----------
       "js-sil" sınıflı butona basılınca _Layout içindeki tek modal açılır.
       Butonun data-sil-url değeri formun adresi olur; onay verilirse POST gönderilir. */
    var silModalElemani = document.getElementById('silModal');
    if (silModalElemani && window.bootstrap) {
        var silModal = new bootstrap.Modal(silModalElemani);
        var silForm = document.getElementById('silForm');
        var silMesaj = document.getElementById('silModalMesaj');
        var silBaslik = document.getElementById('silModalBaslik');
        var silButon = document.getElementById('silModalButon');

        document.querySelectorAll('.js-sil').forEach(function (buton) {
            buton.addEventListener('click', function () {
                silForm.setAttribute('action', buton.dataset.silUrl);
                silBaslik.textContent = buton.dataset.silBaslik || 'Silme Onayı';
                silButon.textContent = buton.dataset.silButon || 'Evet, Sil';
                silMesaj.textContent = buton.dataset.silMesaj ||
                    ('"' + (buton.dataset.silAd || 'Bu kayıt') + '" silinsin mi?');
                silModal.show();
            });
        });
    }

    /* ---------- 3) BAŞARI MESAJINI OTOMATİK KAPAT ---------- */
    document.querySelectorAll('.js-otomatik-kapat').forEach(function (uyari) {
        setTimeout(function () {
            if (window.bootstrap) {
                bootstrap.Alert.getOrCreateInstance(uyari).close();
            } else {
                uyari.remove();
            }
        }, 5000);
    });

    /* ---------- 4) GİRİŞ SAYFASI ---------- */
    // Şifreyi göster / gizle
    document.querySelectorAll('.js-sifre-goster').forEach(function (buton) {
        buton.addEventListener('click', function () {
            var kutu = document.getElementById(buton.dataset.hedef);
            if (!kutu) { return; }
            var gizli = kutu.type === 'password';
            kutu.type = gizli ? 'text' : 'password';
            buton.textContent = gizli ? 'Gizle' : 'Göster';
        });
    });

    // Örnek hesap bilgilerini forma yaz (sunumda hızlı giriş için).
    // Admin butonu e-postayı kendi data-email değerinden alır. Kullanıcı butonu ise
    // data-secim ile gösterilen açılır listeden alır; listeden kişi seçilince form hemen dolar.
    function ornekDoldur(adres, sifreMetni) {
        var email = document.getElementById('Email');
        var sifre = document.getElementById('Sifre');
        if (!email || !sifre || !adres) { return; }

        email.value = adres;
        sifre.value = sifreMetni;
        sifre.focus();

        var bilgi = document.querySelector('.js-ornek-bilgi');
        if (bilgi) {
            bilgi.textContent = adres + ' yazıldı. Giriş Yap butonuna basın.';
        }
    }

    document.querySelectorAll('.js-ornek-giris').forEach(function (buton) {
        var liste = buton.dataset.secim ? document.getElementById(buton.dataset.secim) : null;

        function doldur() {
            ornekDoldur(liste ? liste.value : buton.dataset.email, buton.dataset.sifre);
        }
        buton.addEventListener('click', doldur);
        if (liste) {
            liste.addEventListener('change', doldur);
        }
    });

    // Şifre tekrarı asıl şifreyle aynı mı?
    document.querySelectorAll('.js-sifre-tekrar').forEach(function (tekrar) {
        var asil = document.getElementById(tekrar.dataset.asil);
        if (!asil) { return; }

        function karsilastir() {
            // setCustomValidity boş değilse alan "geçersiz" sayılır ve form gönderilmez.
            tekrar.setCustomValidity(tekrar.value === asil.value ? '' : 'Şifreler aynı değil');
        }
        asil.addEventListener('input', karsilastir);
        tekrar.addEventListener('input', karsilastir);
    });

    /* ---------- 5) KARAKTER SAYACI (açıklama, not, mesaj alanları) ---------- */
    document.querySelectorAll('.js-sayac').forEach(function (alan) {
        var gosterge = alan.parentElement.querySelector('.js-sayac-deger');
        if (!gosterge) { return; }

        function guncelle() {
            gosterge.textContent = alan.value.length;
        }
        alan.addEventListener('input', guncelle);
        guncelle();
    });

    /* ---------- 6) ARAÇ FORMU: beklenen kârı canlı hesapla ---------- */
    var alisKutusu = document.querySelector('.js-alis');
    var satisKutusu = document.querySelector('.js-satis');
    var karSonuc = document.querySelector('.js-kar-sonuc');
    if (alisKutusu && satisKutusu && karSonuc) {
        function beklenenKar() {
            var alis = parseFloat(alisKutusu.value);
            var satis = parseFloat(satisKutusu.value);
            if (isNaN(alis) || isNaN(satis)) {
                karSonuc.textContent = '-';
                karSonuc.classList.remove('text-success', 'text-danger');
                return;
            }
            var kar = satis - alis;
            karSonuc.textContent = paraYaz(kar);
            karRengi(karSonuc, kar);
        }
        alisKutusu.addEventListener('input', beklenenKar);
        satisKutusu.addEventListener('input', beklenenKar);
        beklenenKar();
    }

    /* ---------- 7) SATIŞ FORMU: araç seçilince kârı canlı hesapla ---------- */
    var aracSecimi = document.querySelector('.js-satis-arac');
    var tutarKutusu = document.querySelector('.js-satis-tutar');
    var satisOzet = document.querySelector('.js-satis-ozet');
    if (aracSecimi && tutarKutusu && satisOzet) {
        var ozetAlis = satisOzet.querySelector('.js-ozet-alis');
        var ozetSatis = satisOzet.querySelector('.js-ozet-satis');
        var ozetKar = satisOzet.querySelector('.js-ozet-kar');

        function satisOzetiniGuncelle() {
            var secili = aracSecimi.options[aracSecimi.selectedIndex];
            var alis = secili ? parseFloat(secili.dataset.alis) : NaN;
            var tutar = parseFloat(tutarKutusu.value);

            if (isNaN(alis)) {
                satisOzet.classList.add('d-none'); // araç seçilmemiş
                return;
            }
            satisOzet.classList.remove('d-none');
            ozetAlis.textContent = paraYaz(alis);

            if (isNaN(tutar)) {
                ozetSatis.textContent = '-';
                ozetKar.textContent = '-';
                ozetKar.classList.remove('text-success', 'text-danger');
                return;
            }
            ozetSatis.textContent = paraYaz(tutar);
            ozetKar.textContent = paraYaz(tutar - alis);
            karRengi(ozetKar, tutar - alis);
        }

        aracSecimi.addEventListener('change', function () {
            // Yeni araç seçilince tutar kutusuna aracın liste fiyatı öneri olarak yazılır.
            var secili = aracSecimi.options[aracSecimi.selectedIndex];
            if (secili && secili.dataset.satis) {
                tutarKutusu.value = secili.dataset.satis;
            }
            satisOzetiniGuncelle();
        });
        tutarKutusu.addEventListener('input', satisOzetiniGuncelle);
        satisOzetiniGuncelle();
    }

    /* ---------- 8) TALEP FORMU: test sürüşünde tarih zorunlu ---------- */
    var talepTipi = document.querySelector('.js-talep-tipi');
    var talepTarihi = document.querySelector('.js-talep-tarihi');
    if (talepTipi && talepTarihi) {
        var tarihNotu = document.querySelector('.js-talep-tarih-notu');

        function tarihKurali() {
            var testSurusu = talepTipi.value === talepTipi.dataset.testSurusu;
            talepTarihi.required = testSurusu;
            if (tarihNotu) {
                tarihNotu.textContent = testSurusu
                    ? 'Test sürüşü için tarih seçmek zorunludur.'
                    : 'İsteğe bağlı: galeriye gelmeyi düşündüğünüz tarih.';
            }
        }
        talepTipi.addEventListener('change', tarihKurali);
        tarihKurali();
    }

    /* ---------- 9) ADMIN: talep yanıtlama penceresi ----------
       Her satırdaki "Yanıtla" butonu aynı modalı açar; butonun data-* değerleri modala yazılır. */
    var yanitModalElemani = document.getElementById('yanitModal');
    if (yanitModalElemani && window.bootstrap) {
        var yanitModal = new bootstrap.Modal(yanitModalElemani);

        document.querySelectorAll('.js-yanitla').forEach(function (buton) {
            buton.addEventListener('click', function () {
                document.getElementById('yanitId').value = buton.dataset.id;
                document.getElementById('yanitOzet').textContent = buton.dataset.ozet;
                document.getElementById('yanitMesaj').textContent = buton.dataset.mesaj || 'Kullanıcı mesaj yazmamış.';
                document.getElementById('yanitDurum').value = buton.dataset.durum;
                var not = document.getElementById('yanitNot');
                not.value = buton.dataset.not || '';
                not.dispatchEvent(new Event('input')); // karakter sayacı güncellensin
                yanitModal.show();
            });
        });
    }

    /* ---------- 10) TABLODA HIZLI ARAMA (sayfa yenilenmeden) ----------
       "js-hizli-ara" kutusuna yazıldıkça data-hedef ile gösterilen tablonun
       satırları filtrelenir. */
    document.querySelectorAll('.js-hizli-ara').forEach(function (kutu) {
        var tablo = document.querySelector(kutu.dataset.hedef);
        if (!tablo) { return; }
        var bosSatir = tablo.querySelector('.js-sonuc-yok');

        kutu.addEventListener('input', function () {
            var aranan = kutu.value.toLocaleLowerCase('tr-TR').trim();
            var gorunen = 0;

            tablo.querySelectorAll('tbody tr:not(.js-sonuc-yok)').forEach(function (satir) {
                var uyuyor = satir.textContent.toLocaleLowerCase('tr-TR').indexOf(aranan) !== -1;
                satir.classList.toggle('d-none', !uyuyor);
                if (uyuyor) { gorunen++; }
            });

            if (bosSatir) {
                bosSatir.classList.toggle('d-none', gorunen > 0);
            }
        });
    });

    /* ---------- 11) ARAÇ RESMİ YÜKLENEMEZSE HAZIR ÇİZİMİ GÖSTER ---------- */
    document.querySelectorAll('img.js-resim').forEach(function (resim) {
        function yedegeGec() {
            if (resim.dataset.yedek && resim.getAttribute('src') !== resim.dataset.yedek) {
                resim.setAttribute('src', resim.dataset.yedek);
                resim.parentElement.classList.add('vm-arac-resim-bos');
            }
        }
        resim.addEventListener('error', yedegeGec);
        // Sayfa hazır olmadan önce hata verdiyse olayı kaçırmış olabiliriz:
        if (resim.complete && resim.naturalWidth === 0) {
            yedegeGec();
        }
    });

    /* ---------- 12) ADMIN: BİLDİRİM KUTUCUKLARI ----------
       Admin sayfalarında 10 saniyede bir sunucuya "yeni bildirim var mı?" diye sorulur (fetch).
       Kullanıcı talep oluşturunca, güncelleyince, iptal edince ya da kayıt olunca sağ altta
       bir kutucuk (Bootstrap toast) çıkar ve menüdeki sayı güncellenir.
       Gösterilen son bildirimin numarası sessionStorage'da tutulur; aynı kutucuk iki kez çıkmaz. */
    var bildirimKutusu = document.getElementById('bildirimKutusu');
    if (bildirimKutusu && window.fetch && window.bootstrap) {
        var sonBildirimId = 0;
        try {
            sonBildirimId = parseInt(sessionStorage.getItem('vmBildirimSon') || '0', 10) || 0;
        } catch (hata) { /* saklama kapalıysa 0'dan başlanır */ }

        // Kutucuğu oluşturur. Kullanıcının yazdığı metinler textContent ile eklenir (HTML olarak değil),
        // böylece bir kullanıcı adına kod yazarak sayfaya zararlı içerik sokamaz (XSS koruması).
        function kutucukGoster(bildirim) {
            var kutu = document.createElement('div');
            kutu.className = 'toast vm-bildirim';
            kutu.setAttribute('role', 'status');
            kutu.setAttribute('aria-atomic', 'true');

            var ust = document.createElement('div');
            ust.className = 'toast-header';
            var zil = document.createElement('i');
            zil.className = 'bi bi-bell-fill me-2';
            zil.setAttribute('aria-hidden', 'true');
            var baslik = document.createElement('strong');
            baslik.className = 'me-auto';
            baslik.textContent = bildirim.tur;
            var zaman = document.createElement('small');
            zaman.textContent = bildirim.zaman;
            var kapat = document.createElement('button');
            kapat.type = 'button';
            kapat.className = 'btn-close ms-2';
            kapat.setAttribute('data-bs-dismiss', 'toast');
            kapat.setAttribute('aria-label', 'Kapat');
            ust.append(zil, baslik, zaman, kapat);

            var govde = document.createElement('div');
            govde.className = 'toast-body';
            var mesaj = document.createElement('p');
            mesaj.className = 'mb-2';
            mesaj.textContent = bildirim.mesaj;
            var bag = document.createElement('a');
            bag.href = bildirim.adres;
            bag.className = 'btn btn-sm btn-primary';
            bag.textContent = 'Görüntüle';
            govde.append(mesaj, bag);

            kutu.append(ust, govde);
            bildirimKutusu.appendChild(kutu);

            var toast = new bootstrap.Toast(kutu, { delay: 9000 });
            kutu.addEventListener('hidden.bs.toast', function () { kutu.remove(); });
            toast.show();
        }

        // Menüdeki ve üst şeritteki sayı rozetlerini günceller (0 ise gizler)
        function sayiyiYaz(sayi) {
            document.querySelectorAll('.js-bildirim-sayi').forEach(function (rozet) {
                rozet.textContent = sayi;
                rozet.classList.toggle('d-none', sayi === 0);
            });
        }

        function bildirimleriKontrolEt() {
            // Pencere arkadayken sorulmaz; kutucuk, admin bu pencereye bakarken çıksın diye.
            if (document.hidden) { return; }
            fetch(bildirimKutusu.dataset.adres + '?sonId=' + sonBildirimId, {
                headers: { 'Accept': 'application/json' },
                credentials: 'same-origin'
            })
                .then(function (cevap) { return cevap.ok ? cevap.json() : null; })
                .then(function (veri) {
                    if (!veri) { return; }
                    sayiyiYaz(veri.okunmamis);
                    veri.yeni.forEach(function (bildirim) {
                        kutucukGoster(bildirim);
                        sonBildirimId = Math.max(sonBildirimId, bildirim.id);
                    });
                    try {
                        sessionStorage.setItem('vmBildirimSon', String(sonBildirimId));
                    } catch (hata) { /* saklama kapalıysa sadece bu sayfada tutulur */ }
                })
                .catch(function () { /* bağlantı koptuysa bir sonraki denemede tekrar sorulur */ });
        }

        bildirimleriKontrolEt();
        setInterval(bildirimleriKontrolEt, 10000);
        // Admin başka bir pencereden bu pencereye dönünce 10 saniye beklemeden hemen sorulur.
        document.addEventListener('visibilitychange', function () {
            if (!document.hidden) { bildirimleriKontrolEt(); }
        });
    }

    /* ---------- 13) ARAÇ FORMU: BİLGİSAYARDAN FOTOĞRAF YÜKLEME (11. hafta) ----------
       Dosya seçilince önce burada tür ve boyut kontrol edilir. Sonra fetch ile
       /Araclar/ResimYukle adresine multipart/form-data olarak gönderilir (FormData).
       Sunucu dosyayı kaydedip adresini JSON olarak döndürür; adres "Resim Adresi" kutusuna
       yazılır ve önizleme gösterilir. Araç kaydedilince veritabanına yalnızca bu adres yazılır. */
    document.querySelectorAll('.js-resim-yukle').forEach(function (secici) {
        var form = secici.closest('form');
        var adresKutusu = form.querySelector('#ResimUrl');
        var mesaj = form.querySelector('.js-resim-mesaj');
        var onizleme = form.querySelector('.vm-resim-onizleme');
        var ilkMesaj = mesaj.textContent;

        function mesajYaz(metin, hata) {
            mesaj.textContent = metin;
            mesaj.classList.toggle('text-danger', hata === true);
        }

        // Kayıtlı adres açılamazsa (kırık resim) önizleme gizlenir
        onizleme.addEventListener('error', function () { onizleme.classList.add('d-none'); });

        secici.addEventListener('change', function () {
            var dosya = secici.files[0];
            if (!dosya) { mesajYaz(ilkMesaj, false); return; }

            if (!/\.(jpe?g|png)$/i.test(dosya.name)) {
                mesajYaz('Yalnızca JPG ya da PNG fotoğraf yüklenebilir.', true);
                secici.value = '';
                return;
            }
            if (dosya.size > 2 * 1024 * 1024) {
                mesajYaz('Fotoğraf en fazla 2 MB olabilir.', true);
                secici.value = '';
                return;
            }

            var veri = new FormData();
            veri.append('dosya', dosya);
            // Bütün POST isteklerinde istenen CSRF anahtarı formun gizli alanından alınır
            veri.append('__RequestVerificationToken',
                form.querySelector('input[name="__RequestVerificationToken"]').value);

            mesajYaz('Fotoğraf yükleniyor...', false);
            fetch(secici.dataset.adres, { method: 'POST', body: veri, credentials: 'same-origin' })
                .then(function (cevap) {
                    return cevap.json().then(function (json) { return { tamam: cevap.ok, json: json }; });
                })
                .then(function (sonuc) {
                    if (!sonuc.tamam) {
                        mesajYaz(sonuc.json.hata || 'Fotoğraf yüklenemedi.', true);
                        secici.value = '';
                        return;
                    }
                    adresKutusu.value = sonuc.json.adres;
                    onizleme.src = sonuc.json.adres;
                    onizleme.classList.remove('d-none');
                    mesajYaz('Fotoğraf yüklendi. Kaydet\'e basınca araçla birlikte kaydedilir.', false);
                })
                .catch(function () {
                    mesajYaz('Fotoğraf yüklenemedi; bağlantıyı kontrol edip tekrar deneyin.', true);
                    secici.value = '';
                });
        });
    });
});
