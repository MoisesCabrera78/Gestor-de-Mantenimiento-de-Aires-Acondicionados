using System.ComponentModel.DataAnnotations;

namespace AiresManager.Domain.Entities;

public class Equipo : BaseEntity
{
    public int ClienteId { get; set; }

    [StringLength(100)]
    public string Marca { get; set; } = string.Empty;

    [StringLength(100)]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(100)]
    public string? NumeroSerie { get; set; }

    [StringLength(30)]
    public string? TonelajeBtu { get; set; }

    [StringLength(200)]
    public string? Ubicacion { get; set; }

    public DateOnly? FechaInstalacion { get; set; }

    // Navegación
    public virtual Cliente? Cliente { get; set; }
    public virtual List<Servicio>? Servicios { get; set; }
}
