using ProjectName.Domain.Entities;
using ProjectName.Domain.Interfaces;

namespace ProjectName.Application.Services;

public class GenericService<TEntity> : IGenericService<TEntity>
    where TEntity : EntityBase
{
    protected readonly IUnitOfWork _unitOfWork;

    public GenericService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id)
        => await _unitOfWork.Repository<TEntity>().GetByIdAsync(id);

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        => await _unitOfWork.Repository<TEntity>().GetAllAsync();

    public virtual async Task<TEntity> CreateAsync(TEntity entity)
    {
        await _unitOfWork.Repository<TEntity>().AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        _unitOfWork.Repository<TEntity>().Update(entity);
        await _unitOfWork.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var repo = _unitOfWork.Repository<TEntity>();
        var entity = await repo.GetByIdAsync(id);
        if (entity != null)
        {
            repo.Delete(entity);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}