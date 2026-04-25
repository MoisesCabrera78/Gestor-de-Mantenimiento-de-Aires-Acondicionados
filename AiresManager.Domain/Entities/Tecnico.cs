using System.ComponentModel.DataAnnotations;

namespace AiresManager.Domain.Entities;

public class Tecnico : BaseEntity
{
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Especialidad { get; set; }

    public string NombreCompleto => $"{Nombre} {Apellido}";

    // Navegación
    public virtual List<Servicio>? Servicios { get; set; }
}
