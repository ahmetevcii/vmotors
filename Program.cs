using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VMotors.Data;

var builder = WebApplication.CreateBuilder(args);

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
    secenekler.UseSqlite(builder.Configuration.GetConnectionString("VMotors")));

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
