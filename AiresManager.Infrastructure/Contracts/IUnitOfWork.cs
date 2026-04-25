using AiresManager.Domain.Entities;

namespace AiresManager.Infrastructure.Contracts;

public interface IUnitOfWork
{
    IRepository<Cliente>   Clientes  { get; }
    IRepository<Tecnico>   Tecnicos  { get; }
    IEquipoRepository      Equipos   { get; }
    IServicioRepository    Servicios { get; }

    Task CompleteAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
    void Dispose();
}
