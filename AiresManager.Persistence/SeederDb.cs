using AiresManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiresManager.Persistence;

/// <summary>
/// Datos semilla para la base de datos — mismo patrón que DenounceBeasts.SeederDb
/// </summary>
public static class SeederDb
{
    public static void SeedData(ModelBuilder modelBuilder)
    {
        // ── Clientes ─────────────────────────────────────────────
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Juan Pérez",       Telefono = "809-555-1001", Email = "juan.perez@email.com",  Direccion = "Calle Duarte 45, Santo Domingo",    IsActive = true, CreatedAt = new DateTime(2024, 1, 10) },
            new Cliente { Id = 2, Nombre = "María González",   Telefono = "809-555-1002", Email = "maria.gon@email.com",   Direccion = "Av. 27 de Febrero 120, Santiago",   IsActive = true, CreatedAt = new DateTime(2024, 1, 15) },
            new Cliente { Id = 3, Nombre = "Carlos Rodríguez", Telefono = "809-555-1003", Email = "carlos.rod@email.com",  Direccion = "Los Prados, Res. Las Palmas #8",     IsActive = true, CreatedAt = new DateTime(2024, 2, 5)  },
            new Cliente { Id = 4, Nombre = "Ana Martínez",     Telefono = "809-555-1004", Email = "ana.martinez@email.com",Direccion = "Bella Vista, Calle A #22",           IsActive = true, CreatedAt = new DateTime(2024, 2, 20) },
            new Cliente { Id = 5, Nombre = "Pedro Jiménez",    Telefono = "829-555-1005", Email = "pedro.jim@email.com",   Direccion = "Naco, Av. Lope de Vega 55",         IsActive = true, CreatedAt = new DateTime(2024, 3, 1)  }
        );

        // ── Técnicos ──────────────────────────────────────────────
        modelBuilder.Entity<Tecnico>().HasData(
            new Tecnico { Id = 1, Nombre = "Roberto", Apellido = "Núñez",    Telefono = "809-666-2001", Especialidad = "Refrigeración y HVAC",       IsActive = true, CreatedAt = new DateTime(2023, 6, 1) },
            new Tecnico { Id = 2, Nombre = "Luis",    Apellido = "Féliz",    Telefono = "809-666-2002", Especialidad = "Sistemas Inverter",           IsActive = true, CreatedAt = new DateTime(2023, 6, 1) },
            new Tecnico { Id = 3, Nombre = "Miguel",  Apellido = "Castillo", Telefono = "829-666-2003", Especialidad = "Mantenimiento Preventivo",    IsActive = true, CreatedAt = new DateTime(2023, 7, 15) },
            new Tecnico { Id = 4, Nombre = "José",    Apellido = "Herrera",  Telefono = "849-666-2004", Especialidad = "Instalación y Diagnóstico",   IsActive = true, CreatedAt = new DateTime(2023, 8, 10) }
        );

        // ── Equipos ───────────────────────────────────────────────
        modelBuilder.Entity<Equipo>().HasData(
            new Equipo { Id = 1, ClienteId = 1, Marca = "LG",      Modelo = "Dual Inverter",    NumeroSerie = "LG-2023-001",  TonelajeBtu = "18000 BTU", Ubicacion = "Sala principal",    FechaInstalacion = new DateOnly(2023, 1, 15), IsActive = true, CreatedAt = new DateTime(2023, 1, 15) },
            new Equipo { Id = 2, ClienteId = 1, Marca = "LG",      Modelo = "Dual Inverter",    NumeroSerie = "LG-2023-002",  TonelajeBtu = "12000 BTU", Ubicacion = "Habitación 1",      FechaInstalacion = new DateOnly(2023, 1, 15), IsActive = true, CreatedAt = new DateTime(2023, 1, 15) },
            new Equipo { Id = 3, ClienteId = 2, Marca = "Samsung",  Modelo = "WindFree",         NumeroSerie = "SAM-2022-010", TonelajeBtu = "24000 BTU", Ubicacion = "Oficina",           FechaInstalacion = new DateOnly(2022, 6, 20), IsActive = true, CreatedAt = new DateTime(2022, 6, 20) },
            new Equipo { Id = 4, ClienteId = 3, Marca = "Midea",    Modelo = "Xtreme Save Inv",  NumeroSerie = "MID-2021-055", TonelajeBtu = "18000 BTU", Ubicacion = "Comedor",           FechaInstalacion = new DateOnly(2021, 9, 10), IsActive = true, CreatedAt = new DateTime(2021, 9, 10) },
            new Equipo { Id = 5, ClienteId = 4, Marca = "Carrier",  Modelo = "X-Power Platinum", NumeroSerie = "CAR-2023-099", TonelajeBtu = "36000 BTU", Ubicacion = "Sala de reuniones", FechaInstalacion = new DateOnly(2023, 3, 5),  IsActive = true, CreatedAt = new DateTime(2023, 3, 5)  },
            new Equipo { Id = 6, ClienteId = 5, Marca = "Trane",    Modelo = "XR14",             NumeroSerie = "TRA-2020-033", TonelajeBtu = "24000 BTU", Ubicacion = "Planta baja",       FechaInstalacion = new DateOnly(2020, 11, 22), IsActive = true, CreatedAt = new DateTime(2020, 11, 22) }
        );

        // ── Servicios ─────────────────────────────────────────────
        modelBuilder.Entity<Servicio>().HasData(
            new Servicio { Id = 1, EquipoId = 1, TecnicoId = 1, FechaServicio = new DateTime(2024, 3, 10), TipoServicio = "Mantenimiento", Descripcion = "Limpieza de filtros y revisión general",      Costo = 1500m, Estado = "Completado", IsActive = true, CreatedAt = new DateTime(2024, 3, 10) },
            new Servicio { Id = 2, EquipoId = 2, TecnicoId = 2, FechaServicio = new DateTime(2024, 3, 10), TipoServicio = "Mantenimiento", Descripcion = "Limpieza profunda y carga de gas",              Costo = 2200m, Estado = "Completado", IsActive = true, CreatedAt = new DateTime(2024, 3, 10) },
            new Servicio { Id = 3, EquipoId = 3, TecnicoId = 3, FechaServicio = new DateTime(2024, 4, 5),  TipoServicio = "Reparación",    Descripcion = "Cambio de compresor defectuoso",                Costo = 8500m, Estado = "Completado", IsActive = true, CreatedAt = new DateTime(2024, 4, 5)  },
            new Servicio { Id = 4, EquipoId = 4, TecnicoId = 1, FechaServicio = new DateTime(2024, 4, 20), TipoServicio = "Diagnóstico",   Descripcion = "Equipo no enfría, revisión eléctrica completa", Costo = 800m,  Estado = "Completado", IsActive = true, CreatedAt = new DateTime(2024, 4, 20) },
            new Servicio { Id = 5, EquipoId = 5, TecnicoId = 4, FechaServicio = new DateTime(2024, 5, 1),  TipoServicio = "Mantenimiento", Descripcion = "Mantenimiento preventivo semestral",            Costo = 3000m, Estado = "En Proceso",  IsActive = true, CreatedAt = new DateTime(2024, 5, 1)  },
            new Servicio { Id = 6, EquipoId = 6, TecnicoId = 2, FechaServicio = new DateTime(2024, 5, 15), TipoServicio = "Reparación",    Descripcion = "Fuga de gas detectada, soldadura y recarga",    Costo = 5500m, Estado = "Pendiente",   IsActive = true, CreatedAt = new DateTime(2024, 5, 15) }
        );
    }
}
