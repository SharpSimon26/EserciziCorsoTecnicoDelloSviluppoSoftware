using System.ComponentModel.DataAnnotations;

namespace Test101.Blazor.Models;

public class SumModel
{
    public int Addendo1 { get; set; }
    public int Addendo2 { get; set; }

    [Required(ErrorMessage = "Inserire un codice valido")]
    public string CodiceCiccio { get; set; } = string.Empty;
}
