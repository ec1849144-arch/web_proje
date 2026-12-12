using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VeterinerKlinigi.Models;

public class Hayvan
{
    public int Id { get; set; }
    [Microsoft.AspNetCore.Mvc.ModelBinding.Validation.ValidateNever]
    public string SahipId { get; set; } = "";
    [Required] public string Ad { get; set; } = "";
    [Required] public string Tur { get; set; } = "";
    [Required] public string Irk { get; set; } = "";
    [BindRequired] public DateOnly Dogum { get; set; }
    [BindRequired] public decimal Kilo { get; set; }
    public List<Asi> Asilar { get; set; } = [];
}

public class Asi
{
    public int Id { get; set; }
    public int HayvanId { get; set; }
    [Required] public string Ad { get; set; } = "";
    [BindRequired] public DateOnly Tarih { get; set; }
    public DateOnly? SonrakiDoz { get; set; }
}
