namespace CheckInWeb.Services;

// La pantalla no trabaja con excepciones ni con códigos HTTP: recibe un resultado que
// dice si salió bien y trae el mensaje que la API devolvió (o uno propio si no hubo respuesta).
public class ResultadoApi
{
    public bool Exito { get; init; }
    public string Mensaje { get; init; } = "";

    public static ResultadoApi Ok(string mensaje = "") => new() { Exito = true, Mensaje = mensaje };

    public static ResultadoApi Falla(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}

public class ResultadoApi<T> : ResultadoApi
{
    public T? Valor { get; init; }

    public static ResultadoApi<T> Ok(T valor) => new() { Exito = true, Valor = valor };

    public static new ResultadoApi<T> Falla(string mensaje) => new() { Exito = false, Mensaje = mensaje };
}
