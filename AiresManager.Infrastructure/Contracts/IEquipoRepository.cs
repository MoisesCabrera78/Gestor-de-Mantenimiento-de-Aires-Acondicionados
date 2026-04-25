using AiresManager.Domain.Entities;

namespace AiresManager.Infrastructure.Contracts;

/// <summary>
/// Repositorio especializado para Equipos — incluye consultas con navegación.
/// Mismo patrón que IMunicipalityRepository / ISectorRepository en DenounceBeasts.
/// </summary>
public interface IEquipoRepository : IRepository<Equipo>
{
    Task<List<Equipo>> GetAllWithClienteAsync();
    Task<List<Equipo>> GetByClienteAsync(int clienteId);
    Task<Equipo?> GetByIdWithClienteAsync(int id);
}
