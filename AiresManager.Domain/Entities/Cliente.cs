using System.ComponentModel.DataAnnotations;

namespace AiresManager.Domain.Entities;

public class Cliente : BaseEntity
{
    [StringLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(20)]
    public string Telefono { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Direccion { get; set; }

    // Navegación
    public virtual List<Equipo>? Equipos { get; set; }
}
