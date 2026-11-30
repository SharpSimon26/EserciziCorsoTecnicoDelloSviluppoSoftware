using System.ComponentModel.DataAnnotations;

namespace Test101.Blazor.Models;

public class RegistrationModel
{
    [Required(ErrorMessage = "Campo obbligatorio.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obbligatorio.")]
    public string Cognome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obbligatorio.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campo obbligatorio.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Seleziona la tua pizza preferita")]
    public int? FavoritePizzaID { get; set; }
}
