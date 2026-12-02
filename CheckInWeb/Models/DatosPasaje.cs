using System.ComponentModel.DataAnnotations;

namespace CheckInWeb.Models;

// Lo que completa el usuario en el formulario del pasaje (se envía tal cual a la API).
// "Desde" arma el formulario a partir de un pasaje existente, para editarlo.
public class DatosPasaje
{
    [Required(ErrorMessage = "Seleccione el tipo de vuelo.")]
    public string TipoVuelo { get; set; } = "";

    [Required(ErrorMessage = "Seleccione la tarifa.")]
    public string TipoTarifa { get; set; } = "";

    [Required(ErrorMessage = "El número de vuelo es obligatorio.")]
    public string NroVuelo { get; set; } = "";

    public static DatosPasaje Desde(Pasaje pasaje) => new()
    {
        TipoVuelo = pasaje.TipoVuelo,
        TipoTarifa = pasaje.TipoTarifa,
        NroVuelo = pasaje.NroVuelo
    };
}
