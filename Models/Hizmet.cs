using System.ComponentModel.DataAnnotations;
namespace VeterinerKlinigi.Models;

public class Hizmet
{
    public int Id { get; set; }
    [Required]
    public string Ad { get; set; } = "";
    [Range(1, 1440)]
    public int SureDakika { get; set; }
    [Range(typeof(decimal), "0", "99999999")]
    public decimal Ucret { get; set; }
}
