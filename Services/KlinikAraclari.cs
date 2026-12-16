using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace VeterinerKlinigi.Services;

[McpServerToolType]
public class KlinikAraclari(IHttpContextAccessor http, AsiServisi asilar, RandevuServisi randevular)
{
    private string Sahip => http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException();

    private static bool TarihOku(string tarih, out DateOnly gun) =>
        DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out gun)
        && gun < DateOnly.MaxValue;

    [McpServerTool(Name = "asi_takvimi"), Description("Üyenin hayvanının aşı geçmişini ve yaklaşan dozlarını getirir.")]
    public async Task<string> Takvim(int hayvanId, CancellationToken iptal)
    {
        var liste = await asilar.Listele(Sahip, hayvanId, null, null, iptal);
        if (liste == null) return "Hayvan bulunamadı.";
        var bugun = DateOnly.FromDateTime(RandevuServisi.Simdi);
        var yaklasan = liste.GroupBy(a => a.Ad, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First()).Where(a => a.SonrakiDoz >= bugun).OrderBy(a => a.SonrakiDoz);
        return JsonSerializer.Serialize(new { bugun, yaklasan, gecmis = liste });
    }

    [McpServerTool(Name = "uygun_saatler"), Description("Hizmet ve hayvan için YYYY-MM-DD tarihinde Türkiye saatiyle uygun hekimleri ve 15 dakika aralıklarla başlangıç seçeneklerini verir.")]
    public async Task<string> Saatler(int hayvanId, int hizmetId, string tarih)
    {
        if (!TarihOku(tarih, out var gun)) return "Tarih YYYY-MM-DD biçiminde olmalı.";
        return await randevular.UygunSaatler(Sahip, hayvanId, hizmetId, gun);
    }

    [McpServerTool(Name = "randevu_olustur"), Description("Üye talep ettiğinde YYYY-MM-DD ve HH:mm ile bekleyen randevu oluşturur. Türkiye saati kullanılır.")]
    public async Task<string> Olustur(int hayvanId, int hizmetId, int hekimId, string tarih, string saat)
    {
        if (!TarihOku(tarih, out var gun) || !TimeOnly.TryParseExact(saat, "HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var zaman))
            return "Tarih YYYY-MM-DD ve saat HH:mm biçiminde olmalı.";
        var hata = await randevular.Olustur(Sahip, hayvanId, hizmetId, hekimId, gun, zaman);
        return hata ?? "Randevu oluşturuldu. Durum: Bekliyor.";
    }
}
