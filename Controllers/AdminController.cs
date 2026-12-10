using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(UserManager<IdentityUser> uyeler) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await uyeler.Users.OrderBy(u => u.Email).ToListAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VeterinerAta(string id)
    {
        var uye = await uyeler.FindByIdAsync(id);
        if (uye == null) return NotFound();
        if (!await uyeler.IsInRoleAsync(uye, "Veteriner"))
        {
            var sonuc = await uyeler.AddToRoleAsync(uye, "Veteriner");
            if (!sonuc.Succeeded) return BadRequest("Rol atanamadı.");
        }
        return RedirectToAction(nameof(Index));
    }
}
