using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VMotors.Models;

namespace VMotors.Data;

/// <summary>
/// Veritabanı ile C# sınıfları arasındaki köprü (Entity Framework Core).
/// Her DbSet veritabanında bir tabloya karşılık gelir.
/// </summary>
public class VMotorsContext : DbContext, IDataProtectionKeyContext
{
    public VMotorsContext(DbContextOptions<VMotorsContext> secenekler) : base(secenekler)
    {
    }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Satis> Satislar => Set<Satis>();
    public DbSet<Talep> Talepler => Set<Talep>();
    public DbSet<Bildirim> Bildirimler => Set<Bildirim>();

    // Oturum çerezlerinin şifreleme anahtarları (sadece canlı sunucuda kullanılır)
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void ConfigureConventions(ModelConfigurationBuilder ayarlar)
    {
        // SQLite'ta "decimal" tipi yoktur; para alanlarını sayı (REAL) olarak saklıyoruz.
        ayarlar.Properties<decimal>().HaveConversion<double>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aynı e-posta ile iki kullanıcı olamaz.
        modelBuilder.Entity<Kullanici>()
            .HasIndex(k => k.Email)
            .IsUnique();

        // Satışı olan araç ya da müşteri silinemesin (Restrict).
        modelBuilder.Entity<Satis>()
            .HasOne(s => s.Arac)
            .WithMany(a => a.Satislar)
            .HasForeignKey(s => s.AracId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Satis>()
            .HasOne(s => s.Musteri)
            .WithMany(m => m.Satislar)
            .HasForeignKey(s => s.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);

        // Araç ya da kullanıcı silinirse ona ait talepler de silinsin (Cascade).
        modelBuilder.Entity<Talep>()
            .HasOne(t => t.Arac)
            .WithMany(a => a.Talepler)
            .HasForeignKey(t => t.AracId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Talep>()
            .HasOne(t => t.Kullanici)
            .WithMany(k => k.Talepler)
            .HasForeignKey(t => t.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
