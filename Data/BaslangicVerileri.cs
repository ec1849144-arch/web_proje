using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Data;

public static class BaslangicVerileri
{
    public static async Task Hazirla(IServiceProvider servisler, IConfiguration ayarlar, IWebHostEnvironment ortam)
    {
        var roller = servisler.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var ad in new[] { "Admin", "Veteriner", "Üye" })
        {
            if (!await roller.RoleExistsAsync(ad))
                Kontrol(await roller.CreateAsync(new IdentityRole(ad)));
        }

        if (!ortam.IsDevelopment()) return;
        var numara = ayarlar["Odev:OgrenciNumarasi"]?.Trim();
        if (string.IsNullOrWhiteSpace(numara)) return;
        var adres = $"{numara}@sakarya.edu.tr";
        var uyeler = servisler.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await uyeler.FindByEmailAsync(adres);
        if (admin == null)
        {
            admin = new IdentityUser(adres) { Email = adres };
            admin.PasswordHash = uyeler.PasswordHasher.HashPassword(admin, "sau");
            Kontrol(await uyeler.CreateAsync(admin));
            Kontrol(await uyeler.AddToRoleAsync(admin, "Admin"));
        }
    }

    private static void Kontrol(IdentityResult sonuc)
    {
        if (!sonuc.Succeeded)
            throw new InvalidOperationException(string.Join(", ", sonuc.Errors.Select(e => e.Description)));
    }
}
