using AiresManager.Application.Contracts;
using AiresManager.Application.DTOs;
using AiresManager.Infrastructure.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AiresManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;
    private readonly IUnitOfWork     _unitOfWork;

    public ClientesController(IClienteService clienteService, IUnitOfWork unitOfWork)
    {
        _clienteService = clienteService;
        _unitOfWork     = unitOfWork;
    }

    // GET api/clientes
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var clientes = await _clienteService.GetAllAsync();
        return Ok(clientes);
    }

    // GET api/clientes/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cliente = await _clienteService.GetByIdAsync(id);
        if (cliente == null)
            return NotFound($"Cliente con ID {id} no encontrado.");
        return Ok(cliente);
    }

    // POST api/clientes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClienteDto dto)
    {
        if (dto == null)
            return BadRequest("El cuerpo de la solicitud no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            return BadRequest("El nombre del cliente es obligatorio.");
        if (string.IsNullOrWhiteSpace(dto.Telefono))
            return BadRequest("El teléfono del cliente es obligatorio.");

        var id = await _clienteService.CreateAsync(dto);
        return Ok(new { id, message = "Cliente creado correctamente." });
    }

    // PUT api/clientes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateClienteDto dto)
    {
        if (dto == null || dto.Id != id)
            return BadRequest("Datos inválidos o ID no coincide.");

        try
        {
            await _clienteService.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // DELETE api/clientes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _clienteService.DeleteAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest($"No se pudo eliminar el cliente: {ex.Message}");
        }
    }
}
