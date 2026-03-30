using System.Collections.Generic;
using Domain;

namespace Application;

public interface IRepository<TEntity, TId> where TEntity : IEntity
{
    void Save(TEntity entity);
    void SaveAll(IEnumerable<TEntity> entities);
    TEntity FindById(TId id);
    IReadOnlyList<TEntity> FindAll();
    IReadOnlyList<TEntity> FindAll(int page, int pageSize);
    void DeleteById(TId id);
    bool ExistsById(TId id);
    int Count();
}
