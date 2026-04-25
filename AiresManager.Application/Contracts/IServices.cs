using AiresManager.Application.DTOs;

namespace AiresManager.Application.Contracts;

public interface IClienteService
{
    Task<List<ClienteDto>> GetAllAsync();
    Task<ClienteDto?>      GetByIdAsync(int id);
    Task<int>              CreateAsync(CreateClienteDto dto);
    Task                   UpdateAsync(int id, UpdateClienteDto dto);
    Task                   DeleteAsync(int id);
}

public interface ITecnicoService
{
    Task<List<TecnicoDto>> GetAllAsync();
    Task<TecnicoDto?>      GetByIdAsync(int id);
    Task<int>              CreateAsync(CreateTecnicoDto dto);
    Task                   UpdateAsync(int id, UpdateTecnicoDto dto);
    Task                   DeleteAsync(int id);
}

public interface IEquipoService
{
    Task<List<EquipoDto>> GetAllAsync();
    Task<List<EquipoDto>> GetByClienteAsync(int clienteId);
    Task<EquipoDto?>      GetByIdAsync(int id);
    Task<int>             CreateAsync(CreateEquipoDto dto);
    Task                  UpdateAsync(int id, UpdateEquipoDto dto);
    Task                  DeleteAsync(int id);
}

public interface IServicioService
{
    Task<List<ServicioDto>> GetAllAsync();
    Task<List<ServicioDto>> GetByEstadoAsync(string estado);
    Task<List<ServicioDto>> GetByEquipoAsync(int equipoId);
    Task<ServicioDto?>      GetByIdAsync(int id);
    Task<int>               CreateAsync(CreateServicioDto dto);
    Task                    UpdateAsync(int id, UpdateServicioDto dto);
    Task                    DeleteAsync(int id);
}
