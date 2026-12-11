using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class Hekim
{
    public int Id { get; set; }
    [Required] public string Ad { get; set; } = "";
    [Required] public string Uzmanlik { get; set; } = "";
    [Required] public string Hesap { get; set; } = "";
}

public class Yetkinlik
{
    public int HekimId { get; set; }
    public int HizmetId { get; set; }
}

public class Mesai
{
    public int Id { get; set; }
    public int? HekimId { get; set; }
    [Range(0, 6)] public int Gun { get; set; }
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
    public static readonly string[] Gunler =
        ["Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi"];
}

public record KlinikSayfa(List<Hizmet> Hizmetler, List<Hekim> Hekimler,
    List<Yetkinlik> Yetkiler, List<Mesai> Saatler);
