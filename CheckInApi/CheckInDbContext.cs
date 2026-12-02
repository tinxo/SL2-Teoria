using CheckInApi.Modelos;
using Microsoft.EntityFrameworkCore;
public class CheckInDbContext : DbContext
{
     public CheckInDbContext(DbContextOptions<CheckInDbContext> options) : base(options) { }

    public DbSet<Pasajero> Pasajeros => Set<Pasajero>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pasajero>(pasajero =>
        {
            pasajero.ToTable("Pasajeros");
            pasajero.HasKey(p => p.Id);
            pasajero.Property(p => p.Nombre).IsRequired();
            pasajero.Property(p => p.Documento).IsRequired();
            pasajero.HasIndex(p => p.Documento).IsUnique();

            pasajero.OwnsOne(p => p.Pasaje, pasaje =>
            {
                pasaje.Property(x => x.TipoVuelo).HasColumnName("TipoVuelo");
                pasaje.Property(x => x.TipoTarifa).HasColumnName("TipoTarifa");
                pasaje.Property(x => x.NroVuelo).HasColumnName("NroVuelo");
            });
        });
    }
}