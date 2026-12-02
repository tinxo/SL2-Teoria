namespace CheckInWeb.Models;

// Estos modelos reflejan lo que devuelve la API (los nombres coinciden con el JSON).
// Son "record": objetos de solo lectura, ideales para datos que se reciben y se muestran.
// Para lo que el usuario edita se usan clases aparte (DatosPasajero, DatosPasaje), así la
// pantalla nunca modifica directamente lo que vino de la API.
// Las propiedades calculadas (NombreCompleto, EsFrecuente...) no vienen de la API: son
// ayudas para mostrar, y evitan repetir la misma lógica en cada página.
public record Pasaje(string TipoVuelo, string TipoTarifa, string NroVuelo)
{
    public string TipoVueloTexto => TipoVuelo == "I" ? "Internacional" : "Nacional";
}

public record Pasajero(
    int Id,
    string Nombre,
    string Apellido,
    string Documento,
    string PasajeroFrecuente,
    Pasaje? Pasaje)
{
    public string NombreCompleto =>
        string.IsNullOrWhiteSpace(Apellido) ? Nombre : $"{Apellido}, {Nombre}";

    public bool EsFrecuente => !string.IsNullOrWhiteSpace(PasajeroFrecuente);
}
