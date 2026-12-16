using System.ComponentModel.DataAnnotations;

namespace VMotors.Models;

/// <summary>Sistemdeki rol adları. [Authorize(Roles = ...)] içinde bu sabitler kullanılır.</summary>
public static class Roller
{
    public const string Admin = "Admin";
    public const string Kullanici = "Kullanici";
}

/// <summary>Sisteme giriş yapan kişi (Admin ya da Kullanıcı).</summary>
public class Kullanici
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string AdSoyad { get; set; } = "";

    [Required, StringLength(100)]
    public string Email { get; set; } = "";

    /// <summary>Şifrenin kendisi değil, geri çevrilemeyen özeti (hash) saklanır.</summary>
    [Required]
    public string SifreHash { get; set; } = "";

    [StringLength(20)]
    public string? Telefon { get; set; }

    [Required, StringLength(20)]
    public string Rol { get; set; } = Roller.Kullanici;

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // Bir kullanıcının birden çok talebi olabilir (1 - N ilişki)
    public List<Talep> Talepler { get; set; } = new();
}
