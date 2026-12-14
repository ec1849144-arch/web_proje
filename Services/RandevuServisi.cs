using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class RandevuServisi(KlinikContext db)
{
    public static DateTime Simdi => DateTime.UtcNow.AddHours(3);

    public IQueryable<Hekim> Hekimler(int hizmetId) =>
        db.Hekimler.Where(h => db.Yetkiler.Any(y => y.HekimId == h.Id && y.HizmetId == hizmetId));

    public async Task<string?> Olustur(string sahipId, int hayvanId, int hizmetId,
        int hekimId, DateOnly tarih, TimeOnly saat)
    {
        // SQLite yazma kilidi çakışma sorgusundan önce alınır.
        await using var islem = await db.Database.BeginTransactionAsync();
        var hayvan = await db.Hayvanlar.SingleOrDefaultAsync(h => h.Id == hayvanId && h.SahipId == sahipId);
        if (hayvan == null) return "Kendi hayvanlarınızdan birini seçin.";
        var hizmet = await db.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null) return "Geçerli bir hizmet seçin.";
        var hekim = await Hekimler(hizmetId).SingleOrDefaultAsync(h => h.Id == hekimId);
        if (hekim == null) return "Bu hizmeti veren bir hekim seçin.";

        var hata = await SaatKontrol(hayvanId, hekimId, tarih, saat, hizmet.SureDakika, 0);
        if (hata != null) return hata;
        var bas = tarih.ToDateTime(saat);
        var bitis = bas.AddMinutes(hizmet.SureDakika);
        db.Randevular.Add(new Randevu
        {
            HayvanId = hayvan.Id, HayvanAdi = hayvan.Ad,
            HekimId = hekim.Id, HekimAdi = hekim.Ad,
            HizmetId = hizmet.Id, HizmetAdi = hizmet.Ad,
            Ucret = hizmet.Ucret, SureDakika = hizmet.SureDakika,
            Baslangic = bas, Bitis = bitis
        });
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return null;
    }

    private async Task<string?> SaatKontrol(int hayvanId, int hekimId, DateOnly tarih,
        TimeOnly saat, int sure, int haricId)
    {
        var bas = tarih.ToDateTime(saat);
        if (bas <= Simdi || bas.Ticks % TimeSpan.TicksPerMinute != 0)
            return "Gelecekte bir tarih ve dakika hassasiyetinde saat seçin.";
        var gun = (int)tarih.DayOfWeek;
        var araliklar = await db.Saatler.Where(m => m.Gun == gun &&
            (m.HekimId == null || m.HekimId == hekimId)).ToListAsync();
        bool Sigiyor(Mesai m) => m.Baslangic <= saat &&
            (m.Bitis.ToTimeSpan() - saat.ToTimeSpan()).TotalMinutes >= sure;
        if (!araliklar.Any(m => m.HekimId == null && Sigiyor(m)))
            return "Hizmetin tamamı klinik çalışma saatleri içinde olmalı.";
        if (!araliklar.Any(m => m.HekimId == hekimId && Sigiyor(m)))
            return "Hekim bu sürenin tamamında müsait değil.";
        var bitis = bas.AddMinutes(sure);
        var cakisan = db.Randevular.Where(r => r.Id != haricId && r.Durum != "Reddedildi" && r.Durum != "İptal" &&
            r.Baslangic < bitis && bas < r.Bitis);
        if (await cakisan.AnyAsync(r => r.HekimId == hekimId))
            return "Bu saatte hekimin başka randevusu var.";
        if (await cakisan.AnyAsync(r => r.HayvanId == hayvanId))
            return "Hayvanınızın bu aralıkta başka bir randevusu var.";

        return null;
    }

    public async Task<string?> Ertele(string sahipId, int id, int surum, DateOnly tarih, TimeOnly saat)
    {
        await using var islem = await db.Database.BeginTransactionAsync();
        var kayit = await db.Randevular.SingleOrDefaultAsync(r => r.Id == id && r.Surum == surum
            && r.Durum == "Bekliyor" && db.Hayvanlar.Any(h => h.Id == r.HayvanId && h.SahipId == sahipId));
        if (kayit == null) return "Bu talep artık düzenlenemiyor. Listeyi yenileyin.";
        if (!await Hekimler(kayit.HizmetId).AnyAsync(h => h.Id == kayit.HekimId))
            return "Hekim artık bu hizmeti vermiyor.";
        var hata = await SaatKontrol(kayit.HayvanId, kayit.HekimId, tarih, saat, kayit.SureDakika, id);
        if (hata != null) return hata;
        kayit.Baslangic = tarih.ToDateTime(saat);
        kayit.Bitis = kayit.Baslangic.AddMinutes(kayit.SureDakika);
        kayit.Surum++;
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return null;
    }

    public async Task<string?> Karar(int id, int surum, string hesap, bool admin, bool onay)
    {
        await using var islem = await db.Database.BeginTransactionAsync();
        var kayit = await db.Randevular.SingleOrDefaultAsync(r => r.Id == id && r.Surum == surum
            && r.Durum == "Bekliyor" && (admin || db.Hekimler.Any(h => h.Id == r.HekimId && h.Hesap == hesap)));
        if (kayit == null) return "Talep değişti veya erişim yetkiniz yok.";
        if (onay)
        {
            if (!await Hekimler(kayit.HizmetId).AnyAsync(h => h.Id == kayit.HekimId))
                return "Hekim artık bu hizmeti vermiyor.";
            var hata = await SaatKontrol(kayit.HayvanId, kayit.HekimId,
                DateOnly.FromDateTime(kayit.Baslangic), TimeOnly.FromDateTime(kayit.Baslangic),
                kayit.SureDakika, id);
            if (hata != null) return hata;
        }
        kayit.Durum = onay ? "Onaylandı" : "Reddedildi";
        kayit.Surum++;
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return null;
    }
}
