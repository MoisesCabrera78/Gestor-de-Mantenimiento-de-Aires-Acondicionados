namespace AiresManager.Application.DTOs;

// ── Equipo DTOs ──────────────────────────────────────────────
public class EquipoDto
{
    public int       Id               { get; set; }
    public int       ClienteId        { get; set; }
    public string    ClienteNombre    { get; set; } = string.Empty;
    public string    Marca            { get; set; } = string.Empty;
    public string    Modelo           { get; set; } = string.Empty;
    public string?   NumeroSerie      { get; set; }
    public string?   TonelajeBtu      { get; set; }
    public string?   Ubicacion        { get; set; }
    public DateOnly? FechaInstalacion { get; set; }
    public bool      IsActive         { get; set; }
    public DateTime  CreatedAt        { get; set; }
    public DateTime? UpdatedAt        { get; set; }
    public int       ServiciosCount   { get; set; }
}

public class CreateEquipoDto
{
    public int       ClienteId        { get; set; }
    public string    Marca            { get; set; } = string.Empty;
    public string    Modelo           { get; set; } = string.Empty;
    public string?   NumeroSerie      { get; set; }
    public string?   TonelajeBtu      { get; set; }
    public string?   Ubicacion        { get; set; }
    public DateOnly? FechaInstalacion { get; set; }
}

public class UpdateEquipoDto
{
    public int       Id               { get; set; }
    public int       ClienteId        { get; set; }
    public string    Marca            { get; set; } = string.Empty;
    public string    Modelo           { get; set; } = string.Empty;
    public string?   NumeroSerie      { get; set; }
    public string?   TonelajeBtu      { get; set; }
    public string?   Ubicacion        { get; set; }
    public DateOnly? FechaInstalacion { get; set; }
    public bool      IsActive         { get; set; }
}

// ── Servicio DTOs ────────────────────────────────────────────
public class ServicioDto
{
    public int      Id              { get; set; }
    public int      EquipoId        { get; set; }
    public int      TecnicoId       { get; set; }
    public string   EquipoDesc      { get; set; } = string.Empty;
    public string   ClienteNombre   { get; set; } = string.Empty;
    public string   TecnicoNombre   { get; set; } = string.Empty;
    public DateTime FechaServicio   { get; set; }
    public string   TipoServicio    { get; set; } = string.Empty;
    public string?  Descripcion     { get; set; }
    public decimal  Costo           { get; set; }
    public string   Estado          { get; set; } = string.Empty;
    public string?  Observaciones   { get; set; }
    public bool     IsActive        { get; set; }
    public DateTime CreatedAt       { get; set; }
    public DateTime? UpdatedAt      { get; set; }
}

public class CreateServicioDto
{
    public int      EquipoId      { get; set; }
    public int      TecnicoId     { get; set; }
    public DateTime FechaServicio { get; set; } = DateTime.Now;
    public string   TipoServicio  { get; set; } = string.Empty;
    public string?  Descripcion   { get; set; }
    public decimal  Costo         { get; set; }
    public string   Estado        { get; set; } = "Pendiente";
    public string?  Observaciones { get; set; }
}

public class UpdateServicioDto
{
    public int      Id            { get; set; }
    public int      EquipoId      { get; set; }
    public int      TecnicoId     { get; set; }
    public DateTime FechaServicio { get; set; }
    public string   TipoServicio  { get; set; } = string.Empty;
    public string?  Descripcion   { get; set; }
    public decimal  Costo         { get; set; }
    public string   Estado        { get; set; } = string.Empty;
    public string?  Observaciones { get; set; }
    public bool     IsActive      { get; set; }
}
