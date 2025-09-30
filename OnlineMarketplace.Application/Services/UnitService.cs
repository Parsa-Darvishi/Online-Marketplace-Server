using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Helper;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class UnitService(
    IGenericRepository<Unit> unitRepository,
    IMapper mapper
    ) : IUnitService
{
    public async Task AddAsync(CreateNewUnitInput input, CancellationToken ct)
    {
        var dto = mapper.Map<ColorDTO>(input);
        var entity = mapper.Map<Color>(dto);
        // var entity = mapper.Map<Color>(input);
        await unitRepository.AddAsync(entity, ct);
        try
        {
            await unitRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
            throw new UniqueIndexValidationException(entityName: nameof(TagDTO), propertyName: userMessage);
        }
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var entity = await unitRepository.GetAll()
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity is null)
            throw new NotFoundException(entityName: nameof(Unit), entityId: id);
        unitRepository.Delete(entity);
        try
        {
            await unitRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DeleteConflictException(entityName: nameof(Tag), entityId: id);
        }

        return id;
    }

    public IQueryable<UnitDTO> GetAll()
    {
        return unitRepository.GetAll()
            .ProjectTo<UnitDTO>(mapper.ConfigurationProvider);
    }

    public IQueryable<UnitDTO> GetById(int id)
    {
        return unitRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<UnitDTO>(mapper.ConfigurationProvider);
    }

    public async Task<int> UpdateAsync(UpdateUnitInput input, CancellationToken ct)
    {
        var entity = await unitRepository.GetAll()
          .FirstOrDefaultAsync(x => x.Id == input.Id, ct);

        if (entity == null)
            throw new NotFoundException(entityName: nameof(Tag), entityId: input.Id);

        var dto = mapper.Map<UnitDTO>(input);
        entity =  mapper.Map<Unit>(dto);

        unitRepository.Update(entity);

        try
        {
            await unitRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                          (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

            throw new UniqueIndexValidationException(entityName: nameof(TagDTO), propertyName: userMessage);
        }

        return input.Id;
    }
}
