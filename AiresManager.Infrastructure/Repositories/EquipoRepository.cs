using AiresManager.Domain.Entities;
using AiresManager.Infrastructure.Contracts;
using AiresManager.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AiresManager.Infrastructure.Repositories;

public class EquipoRepository : GenericRepository<Equipo>, IEquipoRepository
{
    private readonly ApplicationDbContext _context;

    public EquipoRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Equipo>> GetAllWithClienteAsync()
        => await _context.Equipos
            .Include(e => e.Cliente)
            .OrderBy(e => e.Marca).ThenBy(e => e.Modelo)
            .ToListAsync();

    public async Task<List<Equipo>> GetByClienteAsync(int clienteId)
        => await _context.Equipos
            .Include(e => e.Cliente)
            .Where(e => e.ClienteId == clienteId)
            .OrderBy(e => e.Marca)
            .ToListAsync();

    public async Task<Equipo?> GetByIdWithClienteAsync(int id)
        => await _context.Equipos
            .Include(e => e.Cliente)
            .FirstOrDefaultAsync(e => e.Id == id);
}
