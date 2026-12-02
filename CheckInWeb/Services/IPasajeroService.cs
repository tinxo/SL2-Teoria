using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Lo que la interfaz necesita de los datos. Las pantallas dependen de esto y no de
// cómo se obtienen: datos de ejemplo hoy, la API después.
public interface IPasajeroService
{
    Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync();
    Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id);
    Task<ResultadoApi> CrearAsync(DatosPasajero datos);
    Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos);
    Task<ResultadoApi> EliminarAsync(int id);
    Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos);
}
