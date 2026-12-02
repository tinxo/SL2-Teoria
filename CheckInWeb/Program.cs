using CheckInWeb.Components;
using CheckInWeb.Services;
using Microsoft.Extensions.Options;

// ============================================================================
// CheckInWeb: interfaz web (Blazor Server) para la API CheckInApi.
//
// Recorrido de un pedido:
//   Página (.razor) --> IPasajeroService --> PasajeroApiClient --> HTTP --> CheckInApi
//
// Las páginas solo conocen la interfaz IPasajeroService. Acá, en un único lugar, se
// decide qué implementación se usa:
//   - PasajeroApiClient:   habla con la API real (lo normal).
//   - PasajeroServiceFalso: datos de ejemplo en memoria, para trabajar sin la API.
// Cambiar de una a otra no requiere tocar ninguna página (inyección de dependencias).
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// Blazor Server: los componentes se ejecutan en el servidor y el navegador recibe los
// cambios por una conexión permanente (SignalR). Por eso el código C# de las páginas
// puede llamar directo a la API sin preocuparse por CORS.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ---- De dónde salen los datos de pasajeros ----
if (builder.Configuration.GetValue<bool>("Api:UsarDatosDeEjemplo"))
{
    // Modo demostración: no hace falta tener la API corriendo
    builder.Services.AddSingleton<IPasajeroService, PasajeroServiceFalso>();
}
else
{
    // La URL de la API sale de la configuración (appsettings.json, appsettings.{Entorno}.json
    // o la variable de entorno Api__BaseUrl). Si falta o no es una URL, la aplicación
    // se detiene al arrancar con un mensaje claro, en lugar de fallar en el primer pedido.
    builder.Services
        .AddOptions<ApiOptions>()
        .Bind(builder.Configuration.GetSection(ApiOptions.Seccion))
        .ValidateDataAnnotations()
        .ValidateOnStart();

    builder.Services.AddHttpClient<IPasajeroService, PasajeroApiClient>((servicios, http) =>
    {
        ApiOptions opciones = servicios.GetRequiredService<IOptions<ApiOptions>>().Value;
        http.BaseAddress = new Uri(opciones.BaseUrl.TrimEnd('/') + "/");
        http.Timeout = TimeSpan.FromSeconds(10);
    });
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Los archivos estáticos (CSS, imágenes) se atienden ANTES de elegir la página. Si no, la
// página "{*ruta}" (que acepta cualquier dirección) respondería también a /app.css.
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
