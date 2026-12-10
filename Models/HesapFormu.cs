using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class HesapFormu
{
    [Required, EmailAddress]
    public string Eposta { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Parola { get; set; } = "";
}
