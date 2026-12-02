using CheckInApi.Modelos;
using Microsoft.EntityFrameworkCore;
public class CheckInDbContext : DbContext
{
     public CheckInDbContext(DbContextOptions<CheckInDbContext> options) : base(options) { }

    public DbSet<Pasajero> Pasajeros => Set<Pasajero>();

    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     modelBuilder.Entity<Pasajero>(pasajero =>
    //     {
    //         pasajero.ToTable("Pasajeros");
    //         pasajero.HasKey(p => p.Id);
    //         pasajero.Property(p => p.Nombre).IsRequired();
    //         pasajero.Property(p => p.Documento).IsRequired();
    //         pasajero.HasIndex(p => p.Documento).IsUnique();

    //         pasajero.OwnsOne(p => p.Pasaje, pasaje =>
    //         {
    //             pasaje.Property(x => x.TipoVuelo).HasColumnName("TipoVuelo");
    //             pasaje.Property(x => x.TipoTarifa).HasColumnName("TipoTarifa");
    //             pasaje.Property(x => x.NroVuelo).HasColumnName("NroVuelo");
    //         });
    //     });
    // }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pasajero>(pasajero =>
        {
            pasajero.ToTable("Pasajeros");

            // Clave primaria: SQLite la genera automáticamente (autoincremental).
            pasajero.HasKey(p => p.Id);

            pasajero.Property(p => p.Nombre).IsRequired();
            pasajero.Property(p => p.Documento).IsRequired();

            // No puede haber dos pasajeros con el mismo documento.
            pasajero.HasIndex(p => p.Documento).IsUnique();

            // Pasaje no tiene identidad propia: es parte del pasajero.
            // Con ToTable se guarda en su propia tabla "Pasajes", relacionada 1 a 1
            // con Pasajeros: la columna PasajeroId es a la vez clave primaria de
            // Pasajes y clave foránea hacia Pasajeros.Id (borrado en cascada).
            pasajero.OwnsOne(p => p.Pasaje, pasaje =>
            {
                pasaje.ToTable("Pasajes");
                pasaje.WithOwner().HasForeignKey("PasajeroId");

                // Las propiedades de Pasaje son de solo lectura (sin set),
                // por eso hay que declararlas explícitamente. EF usa los campos
                // privados (_tipoVuelo, etc.) para cargarlas desde la base.
                pasaje.Property(x => x.TipoVuelo).HasColumnName("TipoVuelo");
                pasaje.Property(x => x.TipoTarifa).HasColumnName("TipoTarifa");
                pasaje.Property(x => x.NroVuelo).HasColumnName("NroVuelo");
            });
        });
    }


}