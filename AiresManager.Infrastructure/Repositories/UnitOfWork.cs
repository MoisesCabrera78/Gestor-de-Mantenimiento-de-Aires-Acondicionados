using AiresManager.Domain.Entities;
using AiresManager.Infrastructure.Contracts;
using AiresManager.Persistence;

namespace AiresManager.Infrastructure.Repositories;

public class UnitOfWork : IDisposable, IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IRepository<Cliente>  Clientes  { get; }
    public IRepository<Tecnico>  Tecnicos  { get; }
    public IEquipoRepository     Equipos   { get; }
    public IServicioRepository   Servicios { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IRepository<Cliente>  clienteRepository,
        IRepository<Tecnico>  tecnicoRepository,
        IEquipoRepository     equipoRepository,
        IServicioRepository   servicioRepository)
    {
        _context  = context;
        Clientes  = clienteRepository;
        Tecnicos  = tecnicoRepository;
        Equipos   = equipoRepository;
        Servicios = servicioRepository;
    }

    public async Task CompleteAsync()
        => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
        => await _context.Database.BeginTransactionAsync();

    public async Task CommitTransactionAsync()
        => await _context.Database.CommitTransactionAsync();

    public async Task RollbackTransactionAsync()
        => await _context.Database.RollbackTransactionAsync();

    public void Dispose()
        => _context.Dispose();
}
