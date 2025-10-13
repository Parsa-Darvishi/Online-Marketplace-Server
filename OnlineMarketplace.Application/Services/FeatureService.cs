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
using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Application.Services;

public class FeatureService(
    IGenericRepository<Feature> featureRepository, 
    IMapper mapper
    ) : IFeatureService
{
    public async Task AddAsync(CreateNewFeatureInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        input.Name = input.Name.TrimAll();

        var dto = mapper.Map<FeatureDTO>(input);
        var entity = mapper.Map<Feature>(dto);
        await featureRepository.AddAsync(entity,ct);
        try
        {
            await featureRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
            throw new UniqueIndexValidationException(entityName: nameof(Feature), propertyName: userMessage);
        }
    }


    public IQueryable<FeatureDTO> GetAll()
    {
        //return featureRepository.GetAll()
        //     .ProjectTo<FeatureDTO>(mapper.ConfigurationProvider);
        return featureRepository.GetAll()
         .Select(f => new FeatureDTO { Id = f.Id, Name = f.Name });
    }

    public IQueryable<FeatureDTO> GetById(int id)
    {
        return featureRepository.GetAll()
            .Where(c => c.Id == id)
            .ProjectTo<FeatureDTO>(mapper.ConfigurationProvider);
    }

    public async Task<int> UpdateAsync(UpdateFeatureInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Name))
            throw new InvalidStringTypeException(nameof(input.Name));

        input.Name = input.Name.TrimAll();

        var entity = await featureRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == input.Id, ct)
            ?? throw new NotFoundException(nameof(Feature), input.Id);

        var dto = mapper.Map<FeatureDTO>(input);
        mapper.Map(dto, entity);

        featureRepository.Update(entity);
        try
        {
            await featureRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
                                          (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var userMessage = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

            throw new UniqueIndexValidationException(entityName: nameof(Feature), propertyName: userMessage);
        }

        return input.Id;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var feature = await featureRepository.GetAll()
                     .FirstOrDefaultAsync(c => c.Id == id, ct)
                      ?? throw new NotFoundException(entityName: nameof(Feature), entityId: id);
        featureRepository.Delete(feature);
        try
        {
            await featureRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DeleteConflictException(entityName: nameof(Feature), entityId: id);
        }
        return id;
    }

}
