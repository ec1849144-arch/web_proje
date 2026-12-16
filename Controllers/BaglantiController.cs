using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class BaglantiController(KlinikContext db, UserManager<IdentityUser> uyeler,
    IOptionsMonitor<BearerTokenOptions> ayarlar) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var sahip = uyeler.GetUserId(User);
        ViewBag.Hayvanlar = await db.Hayvanlar.Where(h => h.SahipId == sahip).ToListAsync();
        ViewBag.Hizmetler = await db.Hizmetler.ToListAsync();
        return View("Index");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Anahtar()
    {
        var bilgiler = new AuthenticationProperties { ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(15) };
        var bilet = new AuthenticationTicket(User, bilgiler, "KlinikMcp");
        ViewBag.Anahtar = ayarlar.Get("KlinikMcp").BearerTokenProtector.Protect(bilet);
        return await Index();
    }
}
