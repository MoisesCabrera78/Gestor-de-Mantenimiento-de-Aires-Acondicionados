using AiresManager.Domain.Entities;
using AiresManager.Infrastructure.Contracts;
using AiresManager.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiresManager.Infrastructure.Repositories;

public class ServicioRepository : GenericRepository<Servicio>, IServicioRepository
{
    private readonly ApplicationDbContext _context;

    public ServicioRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Servicio>> GetAllWithDetailsAsync()
        => await _context.Servicios
            .Include(s => s.Equipo).ThenInclude(e => e!.Cliente)
            .Include(s => s.Tecnico)
            .OrderByDescending(s => s.FechaServicio)
            .ToListAsync();

    public async Task<List<Servicio>> GetByEstadoAsync(string estado)
        => await _context.Servicios
            .Include(s => s.Equipo).ThenInclude(e => e!.Cliente)
            .Include(s => s.Tecnico)
            .Where(s => s.Estado == estado)
            .OrderByDescending(s => s.FechaServicio)
            .ToListAsync();

    public async Task<List<Servicio>> GetByEquipoAsync(int equipoId)
        => await _context.Servicios
            .Include(s => s.Equipo)
            .Include(s => s.Tecnico)
            .Where(s => s.EquipoId == equipoId)
            .OrderByDescending(s => s.FechaServicio)
            .ToListAsync();

    public async Task<Servicio?> GetByIdWithDetailsAsync(int id)
        => await _context.Servicios
            .Include(s => s.Equipo).ThenInclude(e => e!.Cliente)
            .Include(s => s.Tecnico)
            .FirstOrDefaultAsync(s => s.Id == id);
}
