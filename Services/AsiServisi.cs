using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Services;

public record AsiDto(int Id, string Ad, DateOnly Tarih, DateOnly? SonrakiDoz);

public class AsiServisi(KlinikContext db)
{
    public async Task<List<AsiDto>?> Listele(string sahipId, int hayvanId,
        DateOnly? baslangic, DateOnly? bitis, CancellationToken iptal)
    {
        var hayvan = db.Hayvanlar.Where(h => h.Id == hayvanId && h.SahipId == sahipId);
        if (!await hayvan.AnyAsync(iptal)) return null;

        var asilar = hayvan.SelectMany(h => h.Asilar);
        if (baslangic is DateOnly ilk) asilar = asilar.Where(a => a.Tarih >= ilk);
        if (bitis is DateOnly son) asilar = asilar.Where(a => a.Tarih <= son);

        return await asilar.OrderByDescending(a => a.Tarih).ThenByDescending(a => a.Id)
            .Select(a => new AsiDto(a.Id, a.Ad, a.Tarih, a.SonrakiDoz))
            .ToListAsync(iptal);
    }
}
