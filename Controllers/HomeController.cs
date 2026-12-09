using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers;

public class HomeController(KlinikContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var hizmetler = await db.Hizmetler.AsNoTracking().OrderBy(h => h.Ad).ToListAsync();
        return View(hizmetler);
    }
}
