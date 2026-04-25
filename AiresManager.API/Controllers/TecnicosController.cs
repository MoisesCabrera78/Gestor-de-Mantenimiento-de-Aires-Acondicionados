using AiresManager.Application.Contracts;
using AiresManager.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AiresManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TecnicosController : ControllerBase
{
    private readonly ITecnicoService _tecnicoService;

    public TecnicosController(ITecnicoService tecnicoService)
        => _tecnicoService = tecnicoService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _tecnicoService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var tecnico = await _tecnicoService.GetByIdAsync(id);
        return tecnico == null
            ? NotFound($"Técnico con ID {id} no encontrado.")
            : Ok(tecnico);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTecnicoDto dto)
    {
        if (dto == null) return BadRequest("Solicitud vacía.");
        if (string.IsNullOrWhiteSpace(dto.Nombre))   return BadRequest("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(dto.Apellido))  return BadRequest("El apellido es obligatorio.");
        if (string.IsNullOrWhiteSpace(dto.Telefono))  return BadRequest("El teléfono es obligatorio.");

        var id = await _tecnicoService.CreateAsync(dto);
        return Ok(new { id, message = "Técnico creado correctamente." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTecnicoDto dto)
    {
        if (dto == null || dto.Id != id) return BadRequest("Datos inválidos.");
        try { await _tecnicoService.UpdateAsync(id, dto); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await _tecnicoService.DeleteAsync(id); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
}
