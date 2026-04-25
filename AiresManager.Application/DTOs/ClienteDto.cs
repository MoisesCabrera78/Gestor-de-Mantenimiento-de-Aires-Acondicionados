namespace AiresManager.Application.DTOs;

// ── Cliente DTOs ─────────────────────────────────────────────
public class ClienteDto
{
    public int      Id        { get; set; }
    public string   Nombre    { get; set; } = string.Empty;
    public string   Telefono  { get; set; } = string.Empty;
    public string?  Email     { get; set; }
    public string?  Direccion { get; set; }
    public bool     IsActive  { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int      EquiposCount { get; set; }
}

public class CreateClienteDto
{
    public string  Nombre    { get; set; } = string.Empty;
    public string  Telefono  { get; set; } = string.Empty;
    public string? Email     { get; set; }
    public string? Direccion { get; set; }
}

public class UpdateClienteDto
{
    public int     Id        { get; set; }
    public string  Nombre    { get; set; } = string.Empty;
    public string  Telefono  { get; set; } = string.Empty;
    public string? Email     { get; set; }
    public string? Direccion { get; set; }
    public bool    IsActive  { get; set; }
}
