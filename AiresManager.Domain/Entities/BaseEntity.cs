using System.ComponentModel.DataAnnotations;

namespace AiresManager.Domain.Entities;

/// <summary>
/// Clase base abstracta para todas las entidades del dominio.
/// Implementa las propiedades comunes: Id, fechas y estado activo.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }

    [Display(Name = "Fecha de Creación")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Fecha de Actualización")]
    public DateTime? UpdatedAt { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; } = true;
}
