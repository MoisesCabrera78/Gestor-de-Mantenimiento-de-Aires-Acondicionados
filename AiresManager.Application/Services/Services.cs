using AiresManager.Application.Contracts;
using AiresManager.Application.DTOs;
using AiresManager.Domain.Entities;
using AiresManager.Infrastructure.Contracts;
using AutoMapper;

namespace AiresManager.Application.Services;

// ── ClienteService ────────────────────────────────────────────
public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper     _mapper;

    public ClienteService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<List<ClienteDto>> GetAllAsync()
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync();
        return _mapper.Map<List<ClienteDto>>(clientes);
    }

    public async Task<ClienteDto?> GetByIdAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        return cliente == null ? null : _mapper.Map<ClienteDto>(cliente);
    }

    public async Task<int> CreateAsync(CreateClienteDto dto)
    {
        var cliente = _mapper.Map<Cliente>(dto);
        cliente.CreatedAt = DateTime.UtcNow;
        await _unitOfWork.Clientes.AddAsync(cliente);
        await _unitOfWork.CompleteAsync();
        return cliente.Id;
    }

    public async Task UpdateAsync(int id, UpdateClienteDto dto)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Cliente {id} no encontrado.");
        _mapper.Map(dto, cliente);
        cliente.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Clientes.UpdateAsync(cliente);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Clientes.DeleteAsync(id);
        await _unitOfWork.CompleteAsync();
    }
}

// ── TecnicoService ────────────────────────────────────────────
public class TecnicoService : ITecnicoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper     _mapper;

    public TecnicoService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<List<TecnicoDto>> GetAllAsync()
        => _mapper.Map<List<TecnicoDto>>(await _unitOfWork.Tecnicos.GetAllAsync());

    public async Task<TecnicoDto?> GetByIdAsync(int id)
    {
        var t = await _unitOfWork.Tecnicos.GetByIdAsync(id);
        return t == null ? null : _mapper.Map<TecnicoDto>(t);
    }

    public async Task<int> CreateAsync(CreateTecnicoDto dto)
    {
        var tecnico = _mapper.Map<Tecnico>(dto);
        tecnico.CreatedAt = DateTime.UtcNow;
        await _unitOfWork.Tecnicos.AddAsync(tecnico);
        await _unitOfWork.CompleteAsync();
        return tecnico.Id;
    }

    public async Task UpdateAsync(int id, UpdateTecnicoDto dto)
    {
        var tecnico = await _unitOfWork.Tecnicos.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Técnico {id} no encontrado.");
        _mapper.Map(dto, tecnico);
        tecnico.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Tecnicos.UpdateAsync(tecnico);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Tecnicos.DeleteAsync(id);
        await _unitOfWork.CompleteAsync();
    }
}

// ── EquipoService ─────────────────────────────────────────────
public class EquipoService : IEquipoService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper     _mapper;

    public EquipoService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<List<EquipoDto>> GetAllAsync()
        => _mapper.Map<List<EquipoDto>>(await _unitOfWork.Equipos.GetAllWithClienteAsync());

    public async Task<List<EquipoDto>> GetByClienteAsync(int clienteId)
        => _mapper.Map<List<EquipoDto>>(await _unitOfWork.Equipos.GetByClienteAsync(clienteId));

    public async Task<EquipoDto?> GetByIdAsync(int id)
    {
        var e = await _unitOfWork.Equipos.GetByIdWithClienteAsync(id);
        return e == null ? null : _mapper.Map<EquipoDto>(e);
    }

    public async Task<int> CreateAsync(CreateEquipoDto dto)
    {
        var equipo = _mapper.Map<Equipo>(dto);
        equipo.CreatedAt = DateTime.UtcNow;
        await _unitOfWork.Equipos.AddAsync(equipo);
        await _unitOfWork.CompleteAsync();
        return equipo.Id;
    }

    public async Task UpdateAsync(int id, UpdateEquipoDto dto)
    {
        var equipo = await _unitOfWork.Equipos.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Equipo {id} no encontrado.");
        _mapper.Map(dto, equipo);
        equipo.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Equipos.UpdateAsync(equipo);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Equipos.DeleteAsync(id);
        await _unitOfWork.CompleteAsync();
    }
}

// ── ServicioService ───────────────────────────────────────────
public class ServicioService : IServicioService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper     _mapper;

    public ServicioService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper     = mapper;
    }

    public async Task<List<ServicioDto>> GetAllAsync()
        => _mapper.Map<List<ServicioDto>>(await _unitOfWork.Servicios.GetAllWithDetailsAsync());

    public async Task<List<ServicioDto>> GetByEstadoAsync(string estado)
        => _mapper.Map<List<ServicioDto>>(await _unitOfWork.Servicios.GetByEstadoAsync(estado));

    public async Task<List<ServicioDto>> GetByEquipoAsync(int equipoId)
        => _mapper.Map<List<ServicioDto>>(await _unitOfWork.Servicios.GetByEquipoAsync(equipoId));

    public async Task<ServicioDto?> GetByIdAsync(int id)
    {
        var s = await _unitOfWork.Servicios.GetByIdWithDetailsAsync(id);
        return s == null ? null : _mapper.Map<ServicioDto>(s);
    }

    public async Task<int> CreateAsync(CreateServicioDto dto)
    {
        var servicio = _mapper.Map<Servicio>(dto);
        servicio.CreatedAt = DateTime.UtcNow;
        await _unitOfWork.Servicios.AddAsync(servicio);
        await _unitOfWork.CompleteAsync();
        return servicio.Id;
    }

    public async Task UpdateAsync(int id, UpdateServicioDto dto)
    {
        var servicio = await _unitOfWork.Servicios.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Servicio {id} no encontrado.");
        _mapper.Map(dto, servicio);
        servicio.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Servicios.UpdateAsync(servicio);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Servicios.DeleteAsync(id);
        await _unitOfWork.CompleteAsync();
    }
}
