using Ardalis.Specification;

namespace MiTiendaOnlineEntities.Interfaces;

public interface IReadRepository<T> : IReadRepositoryBase<T> where T : class, IAggregateRoot
{ }
