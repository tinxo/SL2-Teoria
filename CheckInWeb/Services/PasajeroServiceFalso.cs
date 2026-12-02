using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Datos de ejemplo en memoria. Responde con los mismos mensajes que la API de la clase 2
// (CheckInApi) para poder cambiarlo por el cliente real sin tocar las pantallas.
public class PasajeroServiceFalso : IPasajeroService
{
    private const int DemoraMs = 400; // simula el tiempo de la red para ver "Cargando…"

    private readonly object candado = new();
    private readonly List<Pasajero> pasajeros = new()
    {
        new(1, "Ana", "Gómez", "30111222", "A1", new Pasaje("N", "P", "AR1766")),
        new(2, "Luis", "Paz", "28444555", "B9", null),
        new(3, "Marta", "Ruiz", "33999000", "", new Pasaje("I", "F", "AR1166"))
    };
    private int ultimoId = 3;

    public async Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync()
    {
        await Task.Delay(DemoraMs);
        lock (candado)
            return ResultadoApi<List<Pasajero>>.Ok(pasajeros.ToList());
    }

    public async Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            Pasajero? pasajero = pasajeros.FirstOrDefault(p => p.Id == id);
            return pasajero is null
                ? ResultadoApi<Pasajero>.Falla($"No se encontró un pasajero con el ID: {id}")
                : ResultadoApi<Pasajero>.Ok(pasajero);
        }
    }

    public async Task<ResultadoApi> CrearAsync(DatosPasajero datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            if (string.IsNullOrWhiteSpace(datos.Documento))
                return ResultadoApi.Falla("Error al crear el pasajero: El documento no puede estar vacío.");
            if (string.IsNullOrWhiteSpace(datos.Nombre))
                return ResultadoApi.Falla("Error al crear el pasajero: El nombre no puede estar vacío.");
            if (pasajeros.Any(p => p.Documento == datos.Documento))
                return ResultadoApi.Falla("Ya existe un pasajero con el mismo documento.");

            pasajeros.Add(new Pasajero(
                ++ultimoId, datos.Nombre, datos.Apellido, datos.Documento, datos.PasajeroFrecuente, null));
            return ResultadoApi.Ok("Pasajero agregado exitosamente.");
        }
    }

    public async Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            int indice = pasajeros.FindIndex(p => p.Id == id);
            if (indice < 0)
                return ResultadoApi.Falla("No existe un pasajero con el ID proporcionado.");

            // "with" copia el registro cambiando solo lo indicado: el pasaje se conserva
            pasajeros[indice] = pasajeros[indice] with
            {
                Nombre = datos.Nombre,
                Apellido = datos.Apellido,
                Documento = datos.Documento,
                PasajeroFrecuente = datos.PasajeroFrecuente
            };
            return ResultadoApi.Ok("Pasajero actualizado exitosamente.");
        }
    }

    public async Task<ResultadoApi> EliminarAsync(int id)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            return pasajeros.RemoveAll(p => p.Id == id) == 0
                ? ResultadoApi.Falla("No existe un pasajero con el ID proporcionado.")
                : ResultadoApi.Ok("Pasajero eliminado exitosamente.");
        }
    }

    public async Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos)
    {
        await Task.Delay(DemoraMs);
        lock (candado)
        {
            int indice = pasajeros.FindIndex(p => p.Id == pasajeroId);
            if (indice < 0)
                return ResultadoApi.Falla("Error al agregar el pasaje a un pasajero inexistente.");

            string[] tarifas = { "P", "B", "PE", "F" };
            if ((datos.TipoVuelo != "N" && datos.TipoVuelo != "I")
                || !tarifas.Contains(datos.TipoTarifa)
                || string.IsNullOrWhiteSpace(datos.NroVuelo))
                return ResultadoApi.Falla("Error al agregar el pasaje al pasajero.");

            pasajeros[indice] = pasajeros[indice] with
            {
                Pasaje = new Pasaje(datos.TipoVuelo, datos.TipoTarifa, datos.NroVuelo.Trim().ToUpper())
            };
            return ResultadoApi.Ok("Pasaje agregado correctamente al pasajero.");
        }
    }
}
