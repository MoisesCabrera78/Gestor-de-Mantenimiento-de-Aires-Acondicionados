using AiresManager.Application.Contracts;
using AiresManager.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AiresManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiciosController : ControllerBase
{
    private readonly IServicioService _servicioService;

    public ServiciosController(IServicioService servicioService)
        => _servicioService = servicioService;

    // GET api/servicios
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _servicioService.GetAllAsync());

    // GET api/servicios/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var servicio = await _servicioService.GetByIdAsync(id);
        return servicio == null
            ? NotFound($"Servicio con ID {id} no encontrado.")
            : Ok(servicio);
    }

    // GET api/servicios/por-estado/Pendiente
    [HttpGet("por-estado/{estado}")]
    public async Task<IActionResult> GetByEstado(string estado)
        => Ok(await _servicioService.GetByEstadoAsync(estado));

    // GET api/servicios/por-equipo/3
    [HttpGet("por-equipo/{equipoId}")]
    public async Task<IActionResult> GetByEquipo(int equipoId)
        => Ok(await _servicioService.GetByEquipoAsync(equipoId));

    // POST api/servicios
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateServicioDto dto)
    {
        if (dto == null)          return BadRequest("Solicitud vacía.");
        if (dto.EquipoId  <= 0)   return BadRequest("EquipoId es obligatorio.");
        if (dto.TecnicoId <= 0)   return BadRequest("TecnicoId es obligatorio.");
        if (string.IsNullOrWhiteSpace(dto.TipoServicio))
            return BadRequest("El tipo de servicio es obligatorio.");
        if (dto.Costo < 0)        return BadRequest("El costo no puede ser negativo.");

        var id = await _servicioService.CreateAsync(dto);
        return Ok(new { id, message = "Servicio creado correctamente." });
    }

    // PUT api/servicios/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateServicioDto dto)
    {
        if (dto == null || dto.Id != id) return BadRequest("Datos inválidos.");
        try { await _servicioService.UpdateAsync(id, dto); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
    }

    // DELETE api/servicios/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try { await _servicioService.DeleteAsync(id); return NoContent(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
}
