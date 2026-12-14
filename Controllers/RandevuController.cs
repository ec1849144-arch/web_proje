using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye"), AutoValidateAntiforgeryToken]
public class RandevuController(KlinikContext db, UserManager<IdentityUser> uyeler,
    RandevuServisi servis) : Controller
{
    private string SahipId => uyeler.GetUserId(User) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Index(int hizmetId, DateOnly? tarih)
    {
        var hayvanlar = db.Hayvanlar.Where(h => h.SahipId == SahipId);
        var hizmetler = await db.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        if (hizmetId == 0) hizmetId = hizmetler.FirstOrDefault()?.Id ?? 0;
        var gun = tarih ?? DateOnly.FromDateTime(RandevuServisi.Simdi);
        var hekimler = await servis.Hekimler(hizmetId).OrderBy(h => h.Ad).ToListAsync();
        var saatler = await db.Saatler.Where(m => m.Gun == (int)gun.DayOfWeek).ToListAsync();
        ViewBag.Saatler = saatler;
        var kayitlar = await db.Randevular.Where(r => hayvanlar.Any(h => h.Id == r.HayvanId))
            .OrderByDescending(r => r.Baslangic).ToListAsync();
        return View(new RandevuSayfa(await hayvanlar.ToListAsync(), hizmetler, hekimler, kayitlar, hizmetId, gun));
    }

    [HttpPost]
    public async Task<IActionResult> Al(int hayvanId, int hizmetId, int hekimId, DateOnly tarih, TimeOnly? saat)
    {
        var hata = !ModelState.IsValid || saat == null || tarih == default
            ? "Tarih ve saat alanlarını kontrol edin."
            : await servis.Olustur(SahipId, hayvanId, hizmetId, hekimId, tarih, saat.Value);
        TempData[hata == null ? "Basari" : "Hata"] = hata ?? "Randevu talebiniz kaydedildi. Onay bekliyor.";
        return RedirectToAction(nameof(Index), new { hizmetId, tarih = tarih == default ? null : tarih.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, int surum, DateOnly tarih, TimeOnly? saat)
    {
        var hata = !ModelState.IsValid || saat == null || tarih == default
            ? "Tarih ve saat girin."
            : await servis.Ertele(SahipId, id, surum, tarih, saat.Value);
        TempData[hata == null ? "Basari" : "Hata"] = hata ?? "Randevu saati güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id, int surum)
    {
        var adet = await db.Randevular.Where(r => r.Id == id && r.Surum == surum
            && (r.Durum == "Bekliyor" || r.Durum == "Reddedildi")
            && db.Hayvanlar.Any(h => h.Id == r.HayvanId && h.SahipId == SahipId)).ExecuteDeleteAsync();
        if (adet == 0) TempData["Hata"] = "Bu talep artık silinemiyor.";
        else TempData["Basari"] = "Talep silindi.";
        return RedirectToAction(nameof(Index));
    }
}
