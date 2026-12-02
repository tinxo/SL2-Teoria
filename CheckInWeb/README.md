# CheckInWeb

Interfaz web para administrar los pasajeros de la aerolínea, como parte del proyecto #2 de teoría de SL2. Consume la API del proyecto #1 ([CheckInApi](../CheckInApi/)) y permite listar, buscar, crear, modificar y eliminar pasajeros, y cargar el pasaje de cada uno.

Está hecha con **Blazor Server** (.NET 10): las páginas se escriben en archivos `.razor` que combinan HTML y C#, y se ejecutan en el servidor.

## Requisitos

- .NET SDK 10
- La API `CheckInApi` corriendo (o el modo con datos de ejemplo, ver más abajo)

## Ejecutar

Se necesitan **dos terminales**, una para cada proyecto.

1. Iniciar la API (desde la carpeta `CheckInApi`):

   ```bash
   dotnet run --launch-profile http
   ```

   Queda disponible en `http://localhost:5129`.

2. Iniciar la aplicación web (desde la carpeta `CheckInWeb`):

   ```bash
   dotnet run
   ```

   Se abre en `http://localhost:5200`.

Si la API no está corriendo, la web arranca igual pero muestra el mensaje *"No se pudo conectar con el servidor"*.

### Trabajar sin la API (datos de ejemplo)

Para probar las pantallas sin levantar la API, cambiar en `appsettings.json`:

```json
"Api": {
  "UsarDatosDeEjemplo": true
}
```

Los datos quedan en memoria y se pierden al cerrar la aplicación.

### Cambiar la dirección de la API

La URL se configura en `appsettings.Development.json` (`Api:BaseUrl`). También se puede indicar con la variable de entorno `Api__BaseUrl`. Si la URL falta o no es válida, la aplicación se detiene al arrancar con un mensaje que lo explica.

## Pantallas

| Dirección | Pantalla |
| --- | --- |
| `/` | Inicio, con un resumen: total de pasajeros, con pasaje y sin pasaje. |
| `/pasajeros` | Lista de pasajeros con buscador (por nombre, apellido o documento). |
| `/pasajeros/nuevo` | Formulario de alta. |
| `/pasajeros/{id}` | Detalle: editar datos, cargar o cambiar el pasaje, eliminar. |

## Estructura del proyecto

```
CheckInWeb/
├── Program.cs                 Configuración: qué servicio se usa y cómo se conecta a la API
├── appsettings*.json          Configuración (URL de la API, modo datos de ejemplo)
├── Models/                    Clases de datos
│   ├── Pasajero.cs            Lo que devuelve la API (Pasajero y Pasaje)
│   ├── DatosPasajero.cs       Lo que completa el usuario en el formulario del pasajero
│   └── DatosPasaje.cs         Lo que completa el usuario en el formulario del pasaje
├── Services/                  Acceso a los datos
│   ├── IPasajeroService.cs    Interfaz: lo que las páginas pueden pedir
│   ├── PasajeroApiClient.cs   Implementación que llama a la API por HTTP
│   ├── PasajeroServiceFalso.cs Implementación con datos de ejemplo en memoria
│   ├── ResultadoApi.cs        Resultado de cada operación (éxito + mensaje)
│   └── ApiOptions.cs          Configuración de la URL de la API
├── Components/
│   ├── Pages/                 Una página por pantalla (tienen @page)
│   ├── Shared/                Componentes reutilizables (formularios, tarjeta, alerta...)
│   └── Layout/                Estructura común: encabezado, menú y pie
└── wwwroot/app.css            Estilos generales
```

Cada componente puede tener su propio archivo `.razor.css`; esos estilos solo se aplican a ese componente.

## Ideas principales

**Las páginas no saben que existe HTTP.** Dependen de la interfaz `IPasajeroService`. En `Program.cs` se decide qué implementación usar (la que llama a la API o la de datos de ejemplo). Es la misma idea que en la API con `IPasajeroRepository`.

**Las operaciones devuelven un `ResultadoApi`, no excepciones.** Cada llamada responde si salió bien y un mensaje. El mensaje de error es el texto que devuelve la API (por ejemplo, *"Ya existe un pasajero con el mismo documento."*), y la página solo lo muestra.

**Los componentes reciben datos por parámetros y avisan con eventos.** Por ejemplo, `FormularioPasajero` valida los campos y, cuando están bien, avisa con `AlGuardar`. La página que lo usa decide qué hacer (crear o modificar). Por eso el mismo formulario sirve para las dos cosas.

**Validación en dos lugares.** El formulario valida lo básico (`[Required]`) para avisar antes de enviar, pero la API es la que decide: si rechaza algo, se muestra su mensaje.

## Relación con la API

| Acción en la web | Pedido a la API |
| --- | --- |
| Ver la lista | `GET /api/Pasajero` |
| Ver el detalle | `GET /api/Pasajero/{id}` |
| Registrar pasajero | `POST /api/Pasajero` |
| Editar datos | `PUT /api/Pasajero/{id}` |
| Eliminar | `DELETE /api/Pasajero/{id}` |
| Cargar o cambiar el pasaje | `POST /api/Pasaje/{id}` |

## Limitaciones conocidas

- Al modificar un pasajero, la API borra su pasaje. La web lo compensa volviendo a enviar el pasaje después de guardar los datos (ver `GuardarPasajero` en `PasajeroDetalle.razor`).
- El documento no se puede cambiar al editar, porque la API lo usa para encontrar al pasajero.
- La API no devuelve el `id` del pasajero recién creado, así que después del alta se vuelve a la lista.
- El equipaje existe en el modelo de la API pero no tiene endpoints, así que la web no lo muestra.
