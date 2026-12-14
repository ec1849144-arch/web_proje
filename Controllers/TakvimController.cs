using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner"), AutoValidateAntiforgeryToken]
public class TakvimController(KlinikContext db, UserManager<IdentityUser> uyeler,
    RandevuServisi servis) : Controller
{
    private string Hesap => uyeler.GetUserId(User) ?? throw new UnauthorizedAccessException();

    public async Task<IActionResult> Index()
    {
        var hekimId = await db.Hekimler.Where(h => h.Hesap == Hesap)
            .Select(h => (int?)h.Id).SingleOrDefaultAsync();
        ViewBag.HekimId = hekimId;
        var liste = db.Randevular.AsNoTracking();
        if (!User.IsInRole("Admin")) liste = liste.Where(r => r.HekimId == hekimId);
        return View(await liste.OrderByDescending(r => r.Durum == "Bekliyor")
            .ThenBy(r => r.Baslangic).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Karar(int id, int surum, bool? onay)
    {
        if (!ModelState.IsValid || onay == null) return BadRequest();
        var hata = await servis.Karar(id, surum, Hesap, User.IsInRole("Admin"), onay.Value);
        TempData["Mesaj"] = hata ?? (onay.Value ? "Randevu onaylandı." : "Randevu reddedildi.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, Authorize(Roles = "Veteriner")]
    public async Task<IActionResult> Tamamla(int id, int surum, string? muayeneNotu)
    {
        var metin = muayeneNotu?.Trim();
        if (!ModelState.IsValid || string.IsNullOrEmpty(metin) || metin.Length > 2000)
        {
            TempData["Mesaj"] = "1–2000 karakter arasında muayene notu girin.";
            return RedirectToAction(nameof(Index));
        }
        var simdi = RandevuServisi.Simdi;
        var adet = await db.Randevular.Where(r => r.Id == id && r.Surum == surum
            && r.Durum == "Onaylandı" && r.Baslangic <= simdi
            && db.Hekimler.Any(h => h.Id == r.HekimId && h.Hesap == Hesap))
            .ExecuteUpdateAsync(set => set.SetProperty(r => r.MuayeneNotu, metin)
                .SetProperty(r => r.Durum, "Tamamlandı").SetProperty(r => r.Surum, surum + 1));
        TempData["Mesaj"] = adet == 1 ? "Muayene notu kaydedildi." : "Bu randevu tamamlanamıyor.";
        return RedirectToAction(nameof(Index));
    }
}
