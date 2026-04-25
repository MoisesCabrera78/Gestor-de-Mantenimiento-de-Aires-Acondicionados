namespace AiresManager.Application.DTOs;

public class TecnicoDto
{
    public int      Id           { get; set; }
    public string   Nombre       { get; set; } = string.Empty;
    public string   Apellido     { get; set; } = string.Empty;
    public string   NombreCompleto { get; set; } = string.Empty;
    public string   Telefono     { get; set; } = string.Empty;
    public string?  Especialidad { get; set; }
    public bool     IsActive     { get; set; }
    public DateTime CreatedAt    { get; set; }
    public DateTime? UpdatedAt   { get; set; }
    public int      ServiciosCount { get; set; }
}

public class CreateTecnicoDto
{
    public string  Nombre       { get; set; } = string.Empty;
    public string  Apellido     { get; set; } = string.Empty;
    public string  Telefono     { get; set; } = string.Empty;
    public string? Especialidad { get; set; }
}

public class UpdateTecnicoDto
{
    public int     Id           { get; set; }
    public string  Nombre       { get; set; } = string.Empty;
    public string  Apellido     { get; set; } = string.Empty;
    public string  Telefono     { get; set; } = string.Empty;
    public string? Especialidad { get; set; }
    public bool    IsActive     { get; set; }
}
