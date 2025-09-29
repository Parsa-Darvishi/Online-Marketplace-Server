using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Interfaces;

public interface IGenericRepository<TEntity>
    where TEntity : BaseModel
{
    IQueryable<TEntity> GetAll();

    IQueryable<TDto> GetAll<TDto>();

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task AddAsync<TDto>(TDto dto, CancellationToken cancellationToken = default);


    void Update(TEntity entity);

    void UpdateRange(IEnumerable<TEntity> entities);
    void UpdateRange(params TEntity[] entities);

    void Delete(TEntity entity);
    void DeleteRange(IEnumerable<TEntity> entities);
    void DeleteRange(params TEntity[] entities);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}