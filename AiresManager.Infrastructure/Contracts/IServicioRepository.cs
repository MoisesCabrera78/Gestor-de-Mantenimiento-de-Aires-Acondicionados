using AiresManager.Domain.Entities;

namespace AiresManager.Infrastructure.Contracts;

public interface IServicioRepository : IRepository<Servicio>
{
    Task<List<Servicio>> GetAllWithDetailsAsync();
    Task<List<Servicio>> GetByEstadoAsync(string estado);
    Task<List<Servicio>> GetByEquipoAsync(int equipoId);
    Task<Servicio?> GetByIdWithDetailsAsync(int id);
}
