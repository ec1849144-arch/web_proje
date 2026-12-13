using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye"), AutoValidateAntiforgeryToken]
public class HayvanController(KlinikContext db, UserManager<IdentityUser> uyeler) : Controller
{
    private string SahipId => uyeler.GetUserId(User) ?? throw new UnauthorizedAccessException();
    private IQueryable<Hayvan> Kayitlar => db.Hayvanlar.Where(h => h.SahipId == SahipId);

    public async Task<IActionResult> Index() =>
        View(await Kayitlar.Include(h => h.Asilar).OrderBy(h => h.Ad).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var kayit = id == 0 ? new Hayvan { Dogum = DateOnly.FromDateTime(DateTime.Today) }
            : await Kayitlar.SingleOrDefaultAsync(h => h.Id == id);
        if (kayit == null) return NotFound();
        return View(kayit);
    }

    [HttpPost]
    public async Task<IActionResult> Form(int id, [Bind("Ad,Tur,Irk,Dogum,Kilo")] Hayvan form)
    {
        var kayit = id == 0 ? new Hayvan { SahipId = SahipId }
            : await Kayitlar.Include(h => h.Asilar).SingleOrDefaultAsync(h => h.Id == id);
        if (kayit == null) return NotFound();
        if (form.Dogum == default || form.Dogum > DateOnly.FromDateTime(DateTime.Today)
            || kayit.Asilar.Any(a => a.Tarih < form.Dogum))
            ModelState.AddModelError("Dogum", "Doğum tarihi bugünden veya kayıtlı bir aşıdan sonra olamaz.");
        if (form.Kilo <= 0)
            ModelState.AddModelError("Kilo", "Kilo sıfırdan büyük olmalı.");
        form.Id = id;
        if (!ModelState.IsValid) return View(form);
        kayit.Ad = form.Ad.Trim();
        kayit.Tur = form.Tur.Trim();
        kayit.Irk = form.Irk.Trim();
        kayit.Dogum = form.Dogum;
        kayit.Kilo = form.Kilo;
        if (id == 0) db.Hayvanlar.Add(kayit);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> AsiForm(int hayvanId, int id = 0)
    {
        var hayvan = await Kayitlar.SingleOrDefaultAsync(h => h.Id == hayvanId);
        if (hayvan == null) return NotFound();
        ViewBag.Hayvan = hayvan;
        var asi = id == 0 ? new Asi { HayvanId = hayvanId, Tarih = DateOnly.FromDateTime(DateTime.Today) }
            : await db.Asilar.SingleOrDefaultAsync(a => a.Id == id && a.HayvanId == hayvanId);
        if (asi == null) return NotFound();
        return View(asi);
    }

    [HttpPost]
    public async Task<IActionResult> AsiForm(int hayvanId, int id, [Bind("Ad,Tarih,SonrakiDoz")] Asi form)
    {
        var hayvan = await Kayitlar.SingleOrDefaultAsync(h => h.Id == hayvanId);
        if (hayvan == null) return NotFound();
        var asi = id == 0 ? new Asi { HayvanId = hayvanId }
            : await db.Asilar.SingleOrDefaultAsync(a => a.Id == id && a.HayvanId == hayvanId);
        if (asi == null) return NotFound();
        if (form.Tarih < hayvan.Dogum || form.Tarih > DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError("Tarih", "Aşı tarihi doğum tarihi ile bugün arasında olmalı.");
        if (form.SonrakiDoz <= form.Tarih)
            ModelState.AddModelError("SonrakiDoz", "Sonraki doz tarihi aşı tarihinden sonra olmalı.");
        if (!ModelState.IsValid)
        {
            ViewBag.Hayvan = hayvan;
            form.Id = id;
            form.HayvanId = hayvanId;
            return View(form);
        }
        asi.Ad = form.Ad.Trim();
        asi.Tarih = form.Tarih;
        asi.SonrakiDoz = form.SonrakiDoz;
        if (id == 0) db.Asilar.Add(asi);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AsiSil(int id)
    {
        var benim = Kayitlar;
        var adet = await db.Asilar.Where(a => a.Id == id && benim.Any(h => h.Id == a.HayvanId))
            .ExecuteDeleteAsync();
        if (adet == 0) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id)
    {
        await using var islem = await db.Database.BeginTransactionAsync();
        if (!await Kayitlar.AnyAsync(h => h.Id == id)) return NotFound();
        if (await db.Randevular.AnyAsync(r => r.HayvanId == id))
            return BadRequest("Randevu kaydı bulunan hayvan silinemez.");
        if (await Kayitlar.Where(h => h.Id == id).ExecuteDeleteAsync() == 0) return NotFound();
        await islem.CommitAsync();
        return RedirectToAction(nameof(Index));
    }
}
