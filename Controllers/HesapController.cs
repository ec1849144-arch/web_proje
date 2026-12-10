using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[AutoValidateAntiforgeryToken]
public class HesapController(UserManager<IdentityUser> uyeler,
    SignInManager<IdentityUser> oturum, UyelikContext db) : Controller
{
    [HttpGet]
    public IActionResult Kayit() => View();

    [HttpPost]
    public async Task<IActionResult> Kayit(HesapFormu form)
    {
        if (!ModelState.IsValid) return View(form);
        await using var islem = await db.Database.BeginTransactionAsync();
        var uye = new IdentityUser(form.Eposta.Trim()) { Email = form.Eposta.Trim() };
        var sonuc = await uyeler.CreateAsync(uye, form.Parola);
        if (sonuc.Succeeded) sonuc = await uyeler.AddToRoleAsync(uye, "Üye");
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
                ModelState.AddModelError("", hata.Description);
            return View(form);
        }
        await islem.CommitAsync();
        await oturum.SignInAsync(uye, false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Giris() => View();

    [HttpPost]
    public async Task<IActionResult> Giris(HesapFormu form)
    {
        if (!ModelState.IsValid) return View(form);
        var sonuc = await oturum.PasswordSignInAsync(form.Eposta.Trim(), form.Parola, false, true);
        if (sonuc.Succeeded) return RedirectToAction("Index", "Home");
        ModelState.AddModelError("", "Giriş başarısız. Bilgilerini kontrol edip tekrar dene.");
        return View(form);
    }

    [HttpPost]
    public async Task<IActionResult> Cikis()
    {
        await oturum.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult YetkiYok() => StatusCode(403, "Bu sayfaya erişim yetkin yok.");
}
