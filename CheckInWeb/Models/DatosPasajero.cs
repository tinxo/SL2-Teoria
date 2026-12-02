using System.ComponentModel.DataAnnotations;

namespace CheckInWeb.Models;

// Lo que completa el usuario en el formulario. Las validaciones de acá mejoran la
// experiencia (avisan antes de enviar); la API sigue siendo la que decide.
public class DatosPasajero
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";

    [Required(ErrorMessage = "El documento es obligatorio.")]
    public string Documento { get; set; } = "";

    public string PasajeroFrecuente { get; set; } = "";

    public static DatosPasajero Desde(Pasajero pasajero) => new()
    {
        Nombre = pasajero.Nombre,
        Apellido = pasajero.Apellido,
        Documento = pasajero.Documento,
        PasajeroFrecuente = pasajero.PasajeroFrecuente
    };
}
