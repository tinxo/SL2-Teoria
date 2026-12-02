using System.Net.Http.Json;
using CheckInWeb.Models;

namespace CheckInWeb.Services;

// Habla con la API real (CheckInApi, clase 2). Traduce las respuestas HTTP a ResultadoApi
// para que las pantallas no sepan nada de HTTP.
//
// La API responde los errores como texto plano ("Ya existe un pasajero con el mismo
// documento.") con código 400 (o 404 al buscar uno que no existe). No hay tipos de error:
// la pantalla solo muestra el mensaje.
public class PasajeroApiClient : IPasajeroService
{
    private const string MensajeSinConexion = "No se pudo conectar con el servidor. Intente nuevamente.";

    private readonly HttpClient http;

    public PasajeroApiClient(HttpClient http)
    {
        this.http = http;
    }

    public Task<ResultadoApi<List<Pasajero>>> ObtenerTodosAsync() =>
        Intentar(async () =>
        {
            HttpResponseMessage respuesta = await http.GetAsync("api/Pasajero");
            if (!respuesta.IsSuccessStatusCode)
                return ResultadoApi<List<Pasajero>>.Falla(await LeerMensaje(respuesta));

            var lista = await respuesta.Content.ReadFromJsonAsync<List<Pasajero>>() ?? new();
            return ResultadoApi<List<Pasajero>>.Ok(lista);
        });

    public Task<ResultadoApi<Pasajero>> ObtenerPorIdAsync(int id) =>
        Intentar(async () =>
        {
            HttpResponseMessage respuesta = await http.GetAsync($"api/Pasajero/{id}");
            if (!respuesta.IsSuccessStatusCode)
                return ResultadoApi<Pasajero>.Falla(await LeerMensaje(respuesta));

            var pasajero = await respuesta.Content.ReadFromJsonAsync<Pasajero>();
            return ResultadoApi<Pasajero>.Ok(pasajero!);
        });

    public Task<ResultadoApi> CrearAsync(DatosPasajero datos) =>
        Intentar(async () => await Resultado(await http.PostAsJsonAsync("api/Pasajero", datos)));

    public Task<ResultadoApi> ModificarAsync(int id, DatosPasajero datos) =>
        Intentar(async () => await Resultado(await http.PutAsJsonAsync($"api/Pasajero/{id}", datos)));

    public Task<ResultadoApi> EliminarAsync(int id) =>
        Intentar(async () => await Resultado(await http.DeleteAsync($"api/Pasajero/{id}")));

    public Task<ResultadoApi> GuardarPasajeAsync(int pasajeroId, DatosPasaje datos) =>
        Intentar(async () => await Resultado(await http.PostAsJsonAsync($"api/Pasaje/{pasajeroId}", datos)));

    // ---- Lo común a todas las operaciones ----

    // Éxito y error vuelven como texto: se lo pasa a la pantalla tal cual
    private static async Task<ResultadoApi> Resultado(HttpResponseMessage respuesta)
    {
        string mensaje = await LeerMensaje(respuesta);
        return respuesta.IsSuccessStatusCode ? ResultadoApi.Ok(mensaje) : ResultadoApi.Falla(mensaje);
    }

    private static async Task<string> LeerMensaje(HttpResponseMessage respuesta)
    {
        string texto = await respuesta.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(texto))
            return texto;

        return respuesta.IsSuccessStatusCode ? "" : $"La API respondió con el código {(int)respuesta.StatusCode}.";
    }

    // Si la API no responde (apagada, puerto equivocado, timeout) no hay código HTTP:
    // se convierte en un resultado con mensaje en lugar de dejar que explote la pantalla.
    private static async Task<ResultadoApi<T>> Intentar<T>(Func<Task<ResultadoApi<T>>> pedido)
    {
        try { return await pedido(); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi<T>.Falla(MensajeSinConexion);
        }
    }

    private static async Task<ResultadoApi> Intentar(Func<Task<ResultadoApi>> pedido)
    {
        try { return await pedido(); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi.Falla(MensajeSinConexion);
        }
    }
}
