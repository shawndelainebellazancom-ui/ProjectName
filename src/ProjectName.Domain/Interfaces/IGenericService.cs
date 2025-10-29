using ProjectName.Domain.Entities;

namespace ProjectName.Domain.Interfaces;

public interface IGenericService<TEntity> where TEntity : EntityBase
{
    Task<TEntity?> GetByIdAsync(Guid id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity> CreateAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(Guid id);
}