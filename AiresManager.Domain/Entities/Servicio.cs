using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AiresManager.Domain.Entities;

public class Servicio : BaseEntity
{
    public int EquipoId { get; set; }
    public int TecnicoId { get; set; }

    public DateTime FechaServicio { get; set; } = DateTime.Now;

    [StringLength(60)]
    public string TipoServicio { get; set; } = string.Empty;
    // Mantenimiento | Reparación | Instalación | Diagnóstico | Garantía

    [StringLength(600)]
    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Costo { get; set; }

    [StringLength(40)]
    public string Estado { get; set; } = "Pendiente";
    // Pendiente | En Proceso | Completado | Cancelado

    [StringLength(600)]
    public string? Observaciones { get; set; }

    // Navegación
    public virtual Equipo? Equipo { get; set; }
    public virtual Tecnico? Tecnico { get; set; }
}
