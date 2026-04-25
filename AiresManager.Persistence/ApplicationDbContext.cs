using AiresManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiresManager.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // DbSets — una por entidad de dominio
    public DbSet<Cliente>  Clientes  { get; set; }
    public DbSet<Tecnico>  Tecnicos  { get; set; }
    public DbSet<Equipo>   Equipos   { get; set; }
    public DbSet<Servicio> Servicios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Cambiar todos los CASCADE a RESTRICT (mismo patrón que DenounceBeasts)
        foreach (var relationship in modelBuilder.Model.GetEntityTypes()
            .SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }

        // Índices únicos explícitos
        modelBuilder.Entity<Tecnico>()
            .HasIndex(t => new { t.Nombre, t.Apellido });

        modelBuilder.Entity<Equipo>()
            .HasIndex(e => e.NumeroSerie);

        // Precisión de decimales
        modelBuilder.Entity<Servicio>()
            .Property(s => s.Costo)
            .HasPrecision(10, 2);

        // Seeding de datos de ejemplo
        SeederDb.SeedData(modelBuilder);
    }
}
