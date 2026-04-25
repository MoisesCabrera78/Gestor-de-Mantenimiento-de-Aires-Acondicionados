using AiresManager.Application.Contracts;
using AiresManager.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AiresManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquiposController : ControllerBase
{
    private readonly IEquipoService _equipoService;

    public EquiposController(IEquipoService equipoService)
        => _equipoService = equipoService;

    // GET api/equipos
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _equipoService.GetAllAsync());

    // GET api/equipos/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var equipo = await _equipoService.GetByIdAsync(id);
        return equipo == null
            ? NotFound($"Equipo con ID {id} no encontrado.")
            : Ok(equipo);
    }

    // GET api/equipos/por-cliente/3
    [HttpGet("por-cliente/{clienteId}")]
    public async Task<IActionResult> GetByCliente(int clienteId)
        => Ok(await _equipoService.GetByClienteAsync(clienteId));

    // POST api/equipos
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEquipoDto dto)
    {
        if (dto == null)            return BadRequest("Solicitud vacía.");
        if (dto.ClienteId <= 0)     return BadRequest("ClienteId es obligatorio.");
        if (string.IsNullOrWhiteSpace(dto.Marca))  return BadRequest("La marca es obligatoria.");
        if (string.IsNullOrWhiteSpace(dto.Modelo)) return BadRequest("El modelo es obligatorio.");

        var id = await _equipoService.CreateAsync(dto);
        return Ok(new { id, message = "Equipo creado correctamente." });
    }

    // PUT api/equipos/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEquipoDto dto)
    {
        if (dto == null || dto.Id != id) return BadRequest("Datos inválidos.");
        try { await _equipoService.UpdateAsync(id, dto); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
    }

    // DELETE api/equipos/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await _equipoService.DeleteAsync(id); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
}
