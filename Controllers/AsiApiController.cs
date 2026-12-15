using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Authorize(Roles = "Üye")]
[Route("api/hayvanlar/{hayvanId:int}/asilar")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AsiApiController(AsiServisi servis, UserManager<IdentityUser> uyeler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<AsiDto>>> Listele(int hayvanId,
        [FromQuery] DateOnly? baslangic, [FromQuery] DateOnly? bitis, CancellationToken iptal)
    {
        var sahipId = uyeler.GetUserId(User);
        if (sahipId == null) return Unauthorized();
        if (baslangic > bitis)
            return Problem(statusCode: 400, detail: "Başlangıç tarihi bitişten sonra olamaz.");

        var sonuc = await servis.Listele(sahipId, hayvanId, baslangic, bitis, iptal);
        if (sonuc == null) return NotFound();
        return Ok(sonuc);
    }
}
