using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;
using VMotors.Helpers;

var builder = WebApplication.CreateBuilder(args);

// Canlı sunucuda (Render) DATABASE_URL tanımlıysa kalıcı PostgreSQL veritabanı kullanılır;
// bilgisayarda çalışırken her zamanki gibi vmotors.db (SQLite) dosyası kullanılır.
var postgresBaglantisi = VeritabaniYardimcisi.PostgresBaglantisi(Environment.GetEnvironmentVariable("DATABASE_URL"));
// PostgreSQL'de tarihleri SQLite'taki gibi saat dilimi olmadan sakla.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Sayı ve tarih alanları formlardan her bilgisayarda aynı şekilde okunsun diye
// uygulamanın kültürünü sabitliyoruz. Ekranda gösterirken Bicim sınıfı Türkçe biçim kullanır.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

// ---------- 1) SERVİSLER ----------

// MVC (Controller + View) desteği
builder.Services.AddControllersWithViews(secenekler =>
{
    // Bütün POST işlemlerinde sahte istek (CSRF) koruması otomatik kontrol edilir.
    secenekler.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Form alanı boş ya da hatalı geldiğinde gösterilen varsayılan mesajlar Türkçe olsun.
    var mesajlar = secenekler.ModelBindingMessageProvider;
    mesajlar.SetValueMustNotBeNullAccessor(_ => "Bu alan zorunludur.");
    mesajlar.SetValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
    mesajlar.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"'{deger}' değeri {alan} alanı için geçerli değil.");
    mesajlar.SetValueMustBeANumberAccessor(alan => $"{alan} alanına sayı girilmelidir.");
});

// Veritabanı bağlantısı (bağlantı cümlesi appsettings.json içinde)
builder.Services.AddDbContext<VMotorsContext>(secenekler =>
{
    if (postgresBaglantisi != null)
        secenekler.UseNpgsql(postgresBaglantisi);
    else
        secenekler.UseSqlite(builder.Configuration.GetConnectionString("VMotors"));
});

// Canlı sunucuda oturum çerezlerinin anahtarları veritabanında saklanır;
// böylece sunucu yeniden başlasa da kullanıcıların (misafirler dahil) oturumu düşmez.
if (postgresBaglantisi != null)
{
    builder.Services.AddDataProtection()
        .PersistKeysToDbContext<VMotorsContext>()
        .SetApplicationName("VMotors");
}

// Kullanıcı girişi: çerez (cookie) tabanlı kimlik doğrulama
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(secenekler =>
    {
        secenekler.LoginPath = "/Hesap/Giris";                     // giriş yapmamış kişi buraya yönlenir
        secenekler.AccessDeniedPath = "/Hesap/ErisimEngellendi";   // yetkisi olmayan kişi buraya yönlenir
        secenekler.ExpireTimeSpan = TimeSpan.FromHours(8);
        secenekler.SlidingExpiration = true;
        secenekler.Cookie.Name = "VMotors.Oturum";

        // Her istekte kullanıcının hâlâ var olduğunu ve rolünün değişmediğini kontrol ediyoruz.
        // Böylece admin bir kullanıcıyı silerse ya da rolünü değiştirirse oturumu hemen geçersiz olur.
        secenekler.Events = new CookieAuthenticationEvents
        {
            // Giriş yapmamış ziyaretçi kullanıcı sayfasına (Panelim, Taleplerim, talep formu) gidince
            // giriş ekranı yerine onun için misafir hesap açılır ve aynı sayfaya geri döner.
            OnRedirectToLogin = async baglam =>
            {
                if (MisafirYardimcisi.MisafireUygun(baglam.Request))
                {
                    var db = baglam.HttpContext.RequestServices.GetRequiredService<VMotorsContext>();
                    await MisafirYardimcisi.OlusturVeOturumAcAsync(baglam.HttpContext, db);
                    var istek = baglam.Request;
                    baglam.Response.Redirect($"{istek.PathBase}{istek.Path}{istek.QueryString}");
                    return;
                }
                baglam.Response.Redirect(baglam.RedirectUri);
            },

            OnValidatePrincipal = async baglam =>
            {
                var db = baglam.HttpContext.RequestServices.GetRequiredService<VMotorsContext>();
                var idMetni = baglam.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                var rol = baglam.Principal?.FindFirstValue(ClaimTypes.Role);

                var gecerli = false;
                if (int.TryParse(idMetni, out var id))
                {
                    var kullanici = await db.Kullanicilar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == id);
                    gecerli = kullanici != null && kullanici.Rol == rol;
                }

                if (!gecerli)
                {
                    baglam.RejectPrincipal();
                    await baglam.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

var app = builder.Build();

// ---------- 2) VERİTABANINI HAZIRLA ----------
// Uygulama ilk açıldığında veritabanı dosyası yoksa oluşturulur ve örnek kayıtlar eklenir.
using (var kapsam = app.Services.CreateScope())
{
    var db = kapsam.ServiceProvider.GetRequiredService<VMotorsContext>();
    db.Database.EnsureCreated();

    // Bildirimler tablosu projeye sonradan eklendi. EnsureCreated, veritabanı dosyası zaten
    // varsa yeni tablo eklemez; bu yüzden eski vmotors.db dosyalarında tablo burada oluşturulur.
    if (db.Database.IsSqlite())
    db.Database.ExecuteSqlRaw(@"CREATE TABLE IF NOT EXISTS ""Bildirimler"" (
        ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Bildirimler"" PRIMARY KEY AUTOINCREMENT,
        ""Tur"" TEXT NOT NULL,
        ""Mesaj"" TEXT NOT NULL,
        ""Baglanti"" TEXT NULL,
        ""Okundu"" INTEGER NOT NULL,
        ""Tarih"" TEXT NOT NULL)");

    OrnekVeri.Doldur(db);
}

// ---------- 3) İSTEK HATTI (MIDDLEWARE) ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Hata");
}
app.UseStatusCodePagesWithReExecute("/Home/Durum/{0}");   // 404 gibi durumlar için özel sayfa

app.UseStaticFiles();      // wwwroot içindeki css, js, resim dosyaları
app.UseRouting();
app.UseAuthentication();   // "Bu kişi kim?"
app.UseAuthorization();    // "Bu kişinin buna yetkisi var mı?"

// Varsayılan adres kalıbı: /Controller/Action/Id
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
