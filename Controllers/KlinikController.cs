using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin"), AutoValidateAntiforgeryToken]
public class KlinikController(KlinikContext db, UserManager<IdentityUser> uyeler) : Controller
{
    public async Task<IActionResult> Index() => View(new KlinikSayfa(
        await db.Hizmetler.OrderBy(h => h.Ad).ToListAsync(),
        await db.Hekimler.OrderBy(h => h.Ad).ToListAsync(),
        await db.Yetkiler.ToListAsync(),
        await db.Saatler.OrderBy(m => m.Gun).ThenBy(m => m.Baslangic).ToListAsync()));

    [HttpGet]
    public async Task<IActionResult> Hizmet(int id = 0)
    {
        var hizmet = id == 0 ? new Hizmet { SureDakika = 30 } : await db.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();
        return View(hizmet);
    }

    [HttpPost]
    public async Task<IActionResult> Hizmet(Hizmet model)
    {
        if (decimal.Round(model.Ucret, 2) != model.Ucret)
            ModelState.AddModelError("Ucret", "En fazla iki ondalık basamak girin.");
        if (!ModelState.IsValid) return View(model);
        var kayit = model.Id == 0 ? new Hizmet() : await db.Hizmetler.FindAsync(model.Id);
        if (kayit == null) return NotFound();
        if (model.Id == 0) db.Hizmetler.Add(kayit);
        kayit.Ad = model.Ad.Trim();
        kayit.Ucret = model.Ucret;
        kayit.SureDakika = model.SureDakika;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task HekimSecenekleri(int[] secilen)
    {
        ViewBag.Hesaplar = await uyeler.GetUsersInRoleAsync("Veteriner");
        ViewBag.Hizmetler = await db.Hizmetler.ToListAsync();
        ViewBag.Secilen = secilen;
    }

    [HttpGet]
    public async Task<IActionResult> Hekim(int id = 0)
    {
        var hekim = id == 0 ? new Hekim() : await db.Hekimler.FindAsync(id);
        if (hekim == null) return NotFound();
        await HekimSecenekleri(await db.Yetkiler.Where(y => y.HekimId == id)
            .Select(y => y.HizmetId).ToArrayAsync());
        return View(hekim);
    }

    [HttpPost]
    public async Task<IActionResult> Hekim(Hekim model, int[] hizmetler)
    {
        var secilen = hizmetler.Distinct().ToArray();
        var hesap = string.IsNullOrEmpty(model.Hesap) ? null : await uyeler.FindByIdAsync(model.Hesap);
        if (hesap == null || !await uyeler.IsInRoleAsync(hesap, "Veteriner"))
            ModelState.AddModelError("Hesap", "Veteriner rolü olan bir hesap seçin.");
        if (await db.Hekimler.AnyAsync(h => h.Hesap == model.Hesap && h.Id != model.Id))
            ModelState.AddModelError("Hesap", "Bu hesap başka bir profile bağlı.");
        if (secilen.Length == 0 || await db.Hizmetler.CountAsync(h => secilen.Contains(h.Id)) != secilen.Length)
            ModelState.AddModelError("", "En az bir geçerli hizmet seçin.");
        if (!ModelState.IsValid)
        {
            await HekimSecenekleri(secilen);
            return View(model);
        }

        await using var islem = await db.Database.BeginTransactionAsync();
        var kayit = model.Id == 0 ? new Hekim() : await db.Hekimler.FindAsync(model.Id);
        if (kayit == null) return NotFound();
        if (model.Id == 0) db.Hekimler.Add(kayit);
        kayit.Ad = model.Ad.Trim();
        kayit.Uzmanlik = model.Uzmanlik.Trim();
        kayit.Hesap = model.Hesap;
        await db.SaveChangesAsync();
        await db.Yetkiler.Where(y => y.HekimId == kayit.Id).ExecuteDeleteAsync();
        foreach (var id in secilen)
            db.Yetkiler.Add(new Yetkinlik { HekimId = kayit.Id, HizmetId = id });
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Uyar(string mesaj)
    {
        TempData["Uyari"] = mesaj;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Saat([Bind("HekimId,Gun,Baslangic,Bitis")] Mesai model)
    {
        if (!ModelState.IsValid || model.Baslangic >= model.Bitis)
            return Uyar("Geçerli bir gün ve başlangıçtan sonra biten bir aralık seçin.");
        await using var islem = await db.Database.BeginTransactionAsync();
        var gun = db.Saatler.Where(m => m.Gun == model.Gun);
        if (model.HekimId.HasValue)
        {
            if (!await db.Hekimler.AnyAsync(h => h.Id == model.HekimId)) return NotFound();
            if (!await gun.AnyAsync(m => m.HekimId == null && m.Baslangic <= model.Baslangic
                && m.Bitis >= model.Bitis))
                return Uyar("Hekimin saatleri kliniğin açık olduğu bir aralıkta olmalı.");
        }
        if (await gun.AnyAsync(m => m.HekimId == model.HekimId &&
            m.Baslangic < model.Bitis && model.Baslangic < m.Bitis))
            return Uyar("Bu aralık mevcut saatlerle çakışıyor.");
        db.Saatler.Add(model);
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(string tur, int id)
    {
        await using var islem = await db.Database.BeginTransactionAsync();
        switch (tur)
        {
            case "hekim":
                if (await db.Randevular.AnyAsync(r => r.HekimId == id))
                    return Uyar("Randevuya bağlı kayıt silinemez.");
                await db.Hekimler.Where(h => h.Id == id).ExecuteDeleteAsync();
                break;
            case "hizmet":
                if (await db.Randevular.AnyAsync(r => r.HizmetId == id))
                    return Uyar("Randevuya bağlı kayıt silinemez.");
                if (await db.Yetkiler.AnyAsync(y => y.HizmetId == id))
                    return Uyar("Önce hizmeti bağlı hekimlerin profilinden kaldırın.");
                await db.Hizmetler.Where(h => h.Id == id).ExecuteDeleteAsync();
                break;
            case "saat":
                var saat = await db.Saatler.FindAsync(id);
                if (saat == null) return NotFound();
                if (saat.HekimId == null && await db.Saatler.AnyAsync(m => m.Gun == saat.Gun &&
                    m.HekimId != null && m.Baslangic < saat.Bitis && m.Bitis > saat.Baslangic))
                    return Uyar("Önce bu aralıktaki hekim saatlerini kaldırın.");
                db.Saatler.Remove(saat);
                await db.SaveChangesAsync();
                break;
            default: return BadRequest();
        }
        await islem.CommitAsync();
        return RedirectToAction(nameof(Index));
    }
}
