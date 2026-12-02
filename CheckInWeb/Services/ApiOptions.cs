using System.ComponentModel.DataAnnotations;

namespace CheckInWeb.Services;

// Se llena desde la configuración, sección "Api".
// La variable de entorno equivalente es Api__BaseUrl (el doble guion bajo separa niveles).
public class ApiOptions
{
    public const string Seccion = "Api";

    [Required(ErrorMessage = "Falta la configuración Api:BaseUrl (variable de entorno Api__BaseUrl).")]
    [Url(ErrorMessage = "Api:BaseUrl tiene que ser una URL completa, por ejemplo http://localhost:5129.")]
    public string BaseUrl { get; set; } = "";
}
