namespace VeterinerKlinigi.Models;

public class Randevu
{
    public int Id { get; set; }
    public int HayvanId { get; set; }
    public int HekimId { get; set; }
    public int HizmetId { get; set; }
    public string HayvanAdi { get; set; } = "";
    public string HekimAdi { get; set; } = "";
    public string HizmetAdi { get; set; } = "";
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string? MuayeneNotu { get; set; }
    public int Surum { get; set; }
    public string Durum { get; set; } = "Bekliyor";
}

public record RandevuSayfa(List<Hayvan> Hayvanlar, List<Hizmet> Hizmetler,
    List<Hekim> Hekimler, List<Randevu> Kayitlar, int HizmetId, DateOnly Tarih);
