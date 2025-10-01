using AutoMapper;
using AutoMapper.Extensions.ExpressionMapping;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.DataAccess.Context;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.DataAccess.Repositories;

public class GenericRepository<TEntity>(
    ApplicationDbContext context, IMapper mapper) : IGenericRepository<TEntity>
    where TEntity : BaseModel
{
    public IQueryable<TEntity> GetAll() => context.Set<TEntity>().AsNoTracking();

    public IQueryable<TDto> GetAll<TDto>() =>
        context.Set<TEntity>()
            .AsNoTracking()
            .ProjectTo<TDto>(mapper.ConfigurationProvider);

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Set<TEntity>().FindAsync(id, cancellationToken);

    public async Task<TDto?> GetByIdAsync<TDto>(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Set<TEntity>()
            .AsNoTracking()
            .Where(e => e.Id == id)
            .ProjectTo<TDto>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await context.Set<TEntity>().AddAsync(entity, cancellationToken);
    public async Task AddAsync<TDto>(TDto dto, CancellationToken cancellationToken = default)
    {
        var entity = mapper.Map<TEntity>(dto);
        await context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }


    public void Update(TEntity entity) => context.Set<TEntity>().Update(entity);
    public void UpdateRange(IEnumerable<TEntity> entities) => context.Set<TEntity>().UpdateRange(entities);
    public void UpdateRange(params TEntity[] entities) => context.Set<TEntity>().UpdateRange(entities);

    public void Delete(TEntity entity) => context.Set<TEntity>().Remove(entity);
    public void DeleteRange(IEnumerable<TEntity> entities) => context.Set<TEntity>().RemoveRange(entities);
    public void DeleteRange(params TEntity[] entities) => context.Set<TEntity>().RemoveRange(entities);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);
}