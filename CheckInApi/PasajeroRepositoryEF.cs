using CheckInApi.Modelos;
using Microsoft.EntityFrameworkCore;

// Implementación de IPasajeroRepository que persiste en SQLite usando Entity Framework Core.
// Cumple el mismo contrato que PasajeroRepositoryArchivo, por eso los servicios
// y controladores no necesitan ningún cambio.
public class PasajeroRepositoryEF : IPasajeroRepository
{
    private readonly CheckInDbContext context;

    public PasajeroRepositoryEF(CheckInDbContext context)
    {
        // el contexto lo inyecta el contenedor de dependencias (ver Program.cs)
        this.context = context;
    }

    // AsNoTracking: EF no "sigue" los objetos que devuelve la consulta.
    // Así el repositorio se comporta igual que el de archivo: devuelve
    // copias, y los cambios se guardan solo al llamar a Actualizar.
    public List<Pasajero> ObtenerTodos()
    {
        return context.Pasajeros.AsNoTracking().ToList();
    }

    public Pasajero? ObtenerPorId(int Id)
    {
        return context.Pasajeros.AsNoTracking().FirstOrDefault(p => p.Id == Id);
    }

    public Pasajero? ObtenerPorDocumento(string documento)
    {
        return context.Pasajeros.AsNoTracking().FirstOrDefault(p => p.Documento == documento);
    }

    public bool Agregar(Pasajero pasajero)
    {
        try
        {
            // No hace falta calcular el Id: lo genera la base de datos.
            context.Pasajeros.Add(pasajero);
            context.SaveChanges(); // acá se ejecuta el INSERT
            return true;
        }
        catch (DbUpdateException)
        {
            // por ejemplo, documento duplicado (índice único)
            return false;
        }
    }

    public bool Actualizar(Pasajero pasajero)
    {
        if (!context.Pasajeros.Any(p => p.Id == pasajero.Id))
        {
            return false; // No se encontró el pasajero a actualizar
        }

        try
        {
            // Update marca la entidad (y su Pasaje) como modificada
            context.Pasajeros.Update(pasajero);
            context.SaveChanges(); // acá se ejecuta el UPDATE
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    public bool Eliminar(int id)
    {
        Pasajero? pasajero = context.Pasajeros.Find(id);
        if (pasajero == null)
        {
            return false; // No se encontró el pasajero a eliminar
        }

        context.Pasajeros.Remove(pasajero);
        context.SaveChanges(); // acá se ejecuta el DELETE
        return true;
    }
}
